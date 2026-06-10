
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotContro.Utility
{
    /// <summary>
    /// Add By james 20211122
    /// Redis 操作类（最简单版）
    /// </summary>
    public class RedisHelper
    {
        private ConnectionMultiplexer Redis { get; set; }
        private IDatabase DB { get; set; }

        private static RedisHelper Instance;

        #region 单例模式 Update by TaoJiang 20221202
        /// <summary>
        /// 构造函数
        /// </summary>
        private RedisHelper(string ConnectionString, int DBNumber)
        {
            //Redis = ConnectionMultiplexer.Connect("47.94.109.100:6381,allowadmin=true,password=Ckzone100");
            //Redis = ConnectionMultiplexer.Connect("47.94.205.149:6381,allowadmin=true,password=123456");
            //DB = Redis.GetDatabase(3);

            Redis = ConnectionMultiplexer.Connect(ConnectionString);
            DB = Redis.GetDatabase(DBNumber);

        }

        // 定义一个标识确保线程同步
        private static readonly object locker = new object();

        /// <summary>
        /// 定义单例
        /// </summary>
        /// <returns></returns>
        public static RedisHelper GetInstance(string ConnectionString, int DBNumber)
        {
            // 当第一个线程运行到这里时，此时会对locker对象 "加锁"，
            // 当第二个线程运行该方法时，首先检测到locker对象为"加锁"状态，该线程就会挂起等待第一个线程解锁
            // lock语句运行完之后（即线程运行完之后）会对该对象"解锁"
            // 双重锁定只需要一句判断就可以了
            if (Instance == null)
            {
                lock (locker)
                {
                    // 如果类的实例不存在则创建，否则直接返回
                    if (Instance == null)
                    {
                        Instance = new RedisHelper(ConnectionString, DBNumber);
                    }
                }
            }

            return Instance;
        }
        #endregion

        /// <summary>
        /// 设置
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="data">值</param>
        /// <param name="cacheTime">时间</param>
        public virtual void Set(string key, object data, int cacheTime = 0)
        {
            if (data == null)
            {
                return;
            }
            var entryBytes = Serialize(data);

            if (cacheTime == 0)
            {
                DB.StringSet(key, entryBytes);
            }
            else
            {
                var expiresIn = TimeSpan.FromMinutes(cacheTime);

                DB.StringSet(key, entryBytes, expiresIn);

               
            }
        }
        /// <summary>
        /// hashset
        /// </summary>
        /// <param name="key"></param>
        /// <param name="values"></param>
        public void HashSet(string key, Dictionary<string, string> values)
        {
            if (string.IsNullOrEmpty(key) || values == null || values.Count == 0)
                return;

            var entries = values
                .Select(v => new HashEntry(v.Key, v.Value ?? ""))
                .ToArray();

            DB.HashSet(key, entries);
        }
        /// <summary>
        /// 获取 Hash 中所有字段和值
        /// </summary>
        public Dictionary<string, T> HashGetAll<T>(string key)
        {
            if (string.IsNullOrEmpty(key))
                return new Dictionary<string, T>();

            var entries = DB.HashGetAll(key);
            var result = new Dictionary<string, T>();

            foreach (var entry in entries)
            {
                result.Add(entry.Name, Deserialize<T>(entry.Value));
            }

            return result;
        }
        public async Task<Dictionary<string, string>> HashGetAllAsync(string key)
        {
            if (string.IsNullOrEmpty(key))
                return new Dictionary<string, string>();

            var entries = await DB.HashGetAllAsync(key);

            return entries.ToDictionary(
                x => x.Name.ToString(),
                x => x.Value.ToString()
            );
        }

        /// <summary>
        /// 设置 Key 过期时间（分钟）
        /// </summary>
        /// <param name="key">Redis Key</param>
        /// <param name="minutes">过期时间（分钟）</param>
        public void SetExpire(string key, int minutes)
        {
            if (string.IsNullOrEmpty(key) || minutes <= 0)
                return;

            DB.KeyExpire(key, TimeSpan.FromMinutes(minutes));
        }
        /// <summary>
        /// 设置多个值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void SetAdd(string key, string value)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value))
                return;

            DB.SetAdd(key, value);
        }
        /// <summary>
        /// 获取全部
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<List<string>> SetMembersAsync(string key)
        {
            var values =await DB.SetMembersAsync(key);
            return values.Select(v => v.ToString()).ToList();
        }

        /// <summary>
        /// 根据键获取值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public virtual T Get<T>(string key)
        {

            var rValue = DB.StringGet(key);
            if (!rValue.HasValue)
            {
                return default(T);
            }

            return Deserialize<T>(rValue);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool StringIncrement(string key, int value, TimeSpan? ts)
        {

            return DB.StringSet(key, value, ts);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public long StringIncrement(string key)
        {

            return DB.StringIncrement(key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public long StringDecrement(string key)
        {

            return DB.StringDecrement(key);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Remove(string key)
        {

            if (DB.KeyExists(key))
            {
                return DB.KeyDelete(key);
            }
            return false;
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="serializedObject"></param>
        /// <returns></returns>
        protected virtual T Deserialize<T>(byte[] serializedObject)
        {
            if (serializedObject == null)
            {
                return default(T);
            }
            var json = Encoding.UTF8.GetString(serializedObject);
            return JsonConvert.DeserializeObject<T>(json);
        }

        /// <summary>
        /// 判断是否已经设置
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public virtual bool KeyExists(string key)
        {
            return DB.KeyExists(key);
        }
        /// <summary>
        /// 判断是否已经设置
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public virtual async Task<bool> KeyExistsAsync(string key)
        {
            return await DB.KeyExistsAsync(key);
        }
        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="data"></param>
        /// <returns>byte[]</returns>
        private byte[] Serialize(object data)
        {
            var json = JsonConvert.SerializeObject(data);
            return Encoding.UTF8.GetBytes(json);
        }
    }
}
