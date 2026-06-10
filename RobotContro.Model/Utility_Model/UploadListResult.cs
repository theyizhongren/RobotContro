using System.Collections.Generic;

namespace RobotContro.Model
{
    /// <summary>
    /// 附件下载参数
    /// </summary>
    public class DownFileNameModel
    {
        /// <summary>
        /// 存储路径
        /// </summary>
        public string filename { get; set; }
    }
    
    public class DownFileIdModel
    {
        /// <summary>
        /// id
        /// </summary>
        public string dbId { get; set; }
        
        /// <summary>
        /// 文件名称
        /// </summary>
        public string fileName { get; set; }
    }
    /// <summary>
    /// 上传多个结果
    /// Add By James 20201102
    /// </summary>
    public class UploadListResult : BaseResult
    {
        /// <summary>
        /// 多个文件
        /// </summary>
        public List<UploadFileModel> DataList { get; set; }
    }

    /// <summary>
    /// 文件上传的类
    /// Add By James 20201102
    /// </summary>
    public class UploadFileModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string dbId { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public string URL { set; get; }

        /// <summary>
        /// 上传时间
        /// </summary>
        public string UploadTime { set; get; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 原始名称
        /// </summary>
        public string OrigName { get; set; }
        
        /// <summary>
        /// 文件类型
        /// </summary>
        public string FileType { get; set; }

        /// <summary>
        /// 大小
        /// </summary>
        public string Size { set; get; }
    }
}
