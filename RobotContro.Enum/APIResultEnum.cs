using System;
using System.ComponentModel;

namespace RobotContro.Enum
{
    public enum APIResultEnum
    {
        //0-999--系统业务异常
        [Description("操作成功")]
        Success = 0,
        [Description("操作失败")]
        Failure = 1,
        [Description("操作错误")]
        Error = 4,
        [Description("传入参数或配置错误")]
        ParasError = 2,
        [Description("没有操作权限")]
        AccessDenied = 3,
        [Description("未知异常，请联系管理员")]
        UnknowError = 999,
        [Description("用户名或者密码不正确")]
        AccountOrPasswordError = 1000,
        [Description("未上传相关文件")]
        FileNotUploadError = 1001,
        [Description("用户权限不足")]
        AuthorizationError = 1002,
        [Description("登录异常,请重新登陆")]
        TokenException = 1003,
        [Description("百度地图接口异常")]
        BDMapAPIException = 1004,
        [Description("单次上传数据数量不得超过3000条")]
        NumberOfDataLessThan3000 = 1005,
        [Description("上传文件列数不正确，请重新检查所上传的文件")]
        FileColumnNumError = 1006,
        [Description("未读取到文件")]
        FileNotExist = 1007,
        [Description("上传文件格式不正确")]
        IncorrectFileFormat = 1008,
        [Description("缺乏传入参数或者传入参数格式有误")]
        AfferentParameterError = 1009,
        [Description("密码或验证码多次输入错误，该用户名已被冻结，请联系管理员")]
        UserFrozenError = 1010,
        [Description("验证码错误")]
        VerificationCodeError = 1011,
        [Description("文件内容异常")]
        FileContentError = 1012,
        [Description("未能找到该路径下的文件")]
        FilePathError = 1013,
        [Description("该批数据已存在，不允许重复录入")]
        DuplicateBatchEntryIsNotAllowed = 1014,
        [Description("单次上传数据数量不得超过10000条")]
        NumberOfDataLessThan10000 = 1015,
        [Description("专利号格式不正确")]
        AppNumFormatError = 1016,
        [Description("token错误或token超时")]
        TokenError = 1018,
        [Description("ID格式不正确")]
        IDError = 1250,



        //1300-1399--用户相关异常
        [Description("新密码不能为空")]
        NewPwdNull = 1300,
        [Description("密码不允许为空")]
        PWDNull = 1301,
        [Description("两次密码不一样")]
        PWDNoSave = 1302,
        [Description("对应的角色不允许为空")]
        UserError3 = 1303,
        [Description("用户名不允许重复")]
        UserError4 = 1304,
        [Description("原密码输入有误")]
        YPwdError = 1305,
        [Description("密码不允许超过30个字符")]
        UserError6 = 1306,


        [Description("调用核心数据管理平台接口异常")]
        CDMSAPIError = 2001,
        [Description("调用第三方接口异常")]
        APIError = 2002,

        [Description("上传文件异常")]
        UpFileError = 3001,
        [Description("不支持该种格式的文件上传")]
        FileExtError = 3017,
        [Description("数据为空")]
        DataNull = 3018,
        [Description("未开始项目不允许申报")]
        ItemNotBegin = 3019,
        [Description("已结束项目不允许申报")]
        ItemEnd = 3020,
        [Description("主题字段不能为空")]
        DirectionSecondNull = 3021,
        [Description("查询不到关联政策")]
        RelationPolicyIdError = 3022,

        [Description("滑块验证失败")]
        DXCodeError = 3036,
        [Description("该手机号未注册，请前往注册页面进行注册")]
        PhoneNumberNotRegister = 4009,
        [Description("该手机号或用户名已注册，请更换后再试")]
        PhoneExist = 4010,
        [Description("短信发送次数超限，请在一小时后再次尝试")]
        MSGErrorTimeTooMore = 4012,
        [Description("短信验证码错误")]
        SMSCodeError = 4013,
        [Description("该手机号不存在")]
        PhoneNumberError = 4016,
        [Description("手机号或用户账号重复")]
        PhoneError = 4021,
        [Description("手机号码不能为空")]
        UserPhoneNumberNULL = 4022,
        [Description("手机号或者密码不正确")]
        PhoneNumberOrPasswordError = 4032,
        [Description("账户或密码输入失败五次后，账号锁定30分钟，请30分钟后再试")]
        ErrorTimeTooMore = 4033,
        [Description("该用户状态异常，请联系管理员")]
        StatusClose = 4034,
        [Description("该账号暂未注册，请先前往注册")]
        AccountNotRegister = 4035,
        [Description("账号昵称不能为空")]
        AccountNull = 4036,
        [Description("账号名称重复")]
        AccountExist = 4037,
        [Description("验证身份失败，请退回到验证身份页面重新进行身份验证")]
        CheckTokenException = 4038,
        [Description("短信验证码错误")]
        NewSMSCodeError = 4039,
        [Description("用户名不允许修改")]
        UserError7 = 4040,
        [Description("两次输入的密码不一样")]
        PwdNoSameError = 4041,
        [Description("原密码错误")]
        OldPWDError = 4042,
        [Description("原密码不正确")]
        PwdError = 4043,
        [Description("实名认证通过后姓名不能修改")]
        UserNameNoUpdate = 4044,
        [Description("社会信用代码已经存在")]
        ComUnicode = 4045,
        [Description("条数据已删除（前台用户提交的数据不允许删除；无删除权限的内容不允许删除）")]
        DeleteCompany = 4046,
        [Description("当前数据不允许删除，数据含有前台用户提交的数据或无删除权限的内容")]
        NoDeleteCompany = 4047,
        [Description("当前数据不允许删除，数据为前台用户提交或无删除权限")]
        NoDeleteCompanySingle = 4052,

        [Description("该角色正在使用中，如需删除，请先前往账号管理，删除该角色下的用户")]
        AdminRoleDeleteNotAllowed = 5011,
        [Description("Id为空")]
        AdminIdNull = 5012,
        [Description("当前数据不存在")]
        AdminUserNull = 5013,
        [Description("密码为空")]
        AdminPwdNull = 5014,
        [Description("审核状态字段输入错误")]
        StatusErro = 5015,
        [Description("当前活动已经报名")]
        ActJoins = 5016,
        [Description("管理员用户存在")]
        AdminUserExist = 5017,
        [Description("该角色正在使用中，如需停用，请先前往账号管理，删除该角色下的用户")]
        AdminRoleCloseNotAllowed = 5018,
        [Description("权限不足")]
        AuthenCodeNull = 5019,
        [Description("您的账号存在异常，暂时无法登录平台")]
        FrontUserJinyong = 5021,
        [Description("数据库无此数据")]
        NoData = 5020,
        [Description("该部门下仍有关联的员工账号，如需删除，请先前往账号管理进行操作")]
        DeptDeleteNotAllowed = 5023,
        [Description("该部门下仍有关联的员工账号，如需停用，请先前往账号管理进行操作")]
        DeptCloseNotAllowed = 5024,
        [Description("该机构名称已存在")]
        InstitutionNameRepeat = 5025,
        [Description("权限不足。您只能审核自己的数据")]
        AuthenErrorApprove = 5026,
        [Description("权限不足。您只能编辑自己的数据")]
        AuthenErrorEdit = 5027,
        [Description("权限不足。您只能新增自己的数据")]
        AuthenErrorAdd = 5028,
        [Description("权限不足。您只能删除自己的数据")]
        AuthenErrorDelete = 5029,
        [Description("权限不足。您只能导出自己的数据")]
        AuthenErrorExport = 5030,
        [Description("不允许删除自己的账号")]
        SelfDeleteNotAllowed = 5031,
        [Description("不能停用自己的账号或者修改自己的账号所对应的的角色")]
        SelfModifyNotAllowed = 5032,
        [Description("账号名称重复")]
        AccountRepeat = 5034,
        [Description("实名认证未通过，不能查看数据")]
        CertificateStatusNo = 5039,
        [Description("实名认证未通过，不能操作数据")]
        CertificateStatusNoOpt = 5042,
        [Description("当前数据已经收藏")]
        MyFavoritesRepeat = 5045,
        [Description("用户密码需满足8位以上，由数字、字母、符号组成")]
        PasswordError = 5047,
        [Description("用户账号不能为空")]
        AccountNullError = 5048,
        [Description("密码不能为空")]
        PasswordNullError = 5049,
        [Description("连续失败五次后，账号锁定30分钟，请30分钟后再试")]
        PassTooMore = 5050,
        [Description("您已超过一个季度未修改密码，请尽快修改密码！")]
        PassWordUpdateMore = 5051,
        [Description("ID无效或为空！")]
        objectIDNull = 5053,
        [Description("名称不能为空")]
        NameNull = 5055,
        [Description("该名称已存在")]
        NameRepea = 5056,
        [Description("该厂区名称已存在")]
        FactoryAreaNameRepea = 5057,
        [Description("该机器人名称已存在")]
        RobotNameRepea = 5058,
        [Description("该检测点名称已存在")]
        InspectionPointRepea = 5059,
        [Description("该路线名称已存在")]
        RouteNameRepea = 5060,
        [Description("机器人已被控制")]
        RobotControl = 5061,
        [Description("机器人硬件错误")]
        RobotHW = 5062,
        [Description("当前机器人已离线，无法进行该操作")]
        RobotOffline = 5063,
        [Description("该任务名称已存在")]
        TaskNameRepea = 5064,
        [Description("选中的内容包含正在使用的巡检点，请先前往路线页解除对该巡检点占用")]
        PointExist = 5065,
        [Description("选中的内容包含正在使用的巡检路线，请先前往任务页解除对该巡检路线占用")]
        TaskExist = 5066,
        [Description("请先将该厂区下巡检点、巡检项、巡检路线、巡检任务删除后，再删除厂区")]
        FactoryExist = 5067,
        [Description("当前用户未录制视频")]
        UserNoStart = 5068,
        [Description("没有选择任何图片")]
        NoSelectdImg = 5069,
        [Description("用户名不能为空")]
        UserNameNull = 5070,
        [Description("用户名重复")]
        UserNameRepeat = 5071,
        [Description("访问前后台接口的角色信息未初始化")]
        ViewRoleNull = 5072,
        [Description("机器人系统UDP请求超时，请稍后重试")]
        UdpTimeOut = 5073,
        [Description("任务下发失败。任务将无法按时执行。请联系管理员！")]
        UdpTaskAddError = 5074,
        [Description("任务正在执行，不允许修改。请稍后重试")]
        UdpTaskModifyError = 5075,
        [Description("任务正在执行，不允许删除。请稍后重试")]
        UdpTaskDeleteError = 5076,
        [Description("用户正在控制该机器人，其他人暂时无法控制")]
        ControlNotAlowed = 5077,
        [Description("请先将机器人暂停或停止巡检之后，再点击返航")]
        UnableToReturn = 5078,
        [Description("执行充电任务时发生异常，请联系管理员")]
        ReturnFailed = 5079,
        [Description("当前机器人正在被手动控制，无法启动巡检")]
        RobotAreControlledNotStart = 5080,
        [Description("当前机器人正在被手动控制，无法一键返航")]
        RobotAreControlledNotBack = 5081,
        [Description("当前机器人处于紧急制动状态，请及时处理")]
        RobotAreBraking = 5082,
        [Description("定时任务在进行持久化时发生异常，请联系管理员")]
        RobotTimerError = 5083,
        [Description("未获取到数据")]
        DataIsEmpty = 5084,
        [Description("当前机器人已离线，无法进行该操作")]
        RobotIsOffline = 5085,
        [Description("机器人的视频地址未配置或配置有误")]
        RobotUrlError = 5086,
        [Description("传入的机器人的Id有误")]
        RobotIdError = 5087,
        [Description("当前厂区下没有充电桩，请联系管理员")]
        NoChargingStation = 5088,
        [Description("已经处于充电途中")]
        ChargingException1 = 5089,
        [Description("已经处于充电中")]
        ChargingException2 = 5090,
        [Description("触发AEB，无法一键返航")]
        ChargingException3 = 5091,
        [Description("遥控器接管中，无法一键返航")]
        ChargingException4 = 5092,
        [Description("故障中，无法一键返航")]
        ChargingException5 = 5093,
        [Description("紧急制动中，无法一键返航")]
        ChargingException6 = 5094,
        [Description("语音数据不能为空")]
        VoiceCannotBeEmpty = 5095,
        [Description("语音数据超过最大限制（2MB）")]
        VoiceExceedingTheMaximum = 5096,
        [Description("调用大模型异常")]
        VoiceProcessingFailed = 5097,
        [Description("当前用户还有未完成的流程")]
        HasUnfinishedProcesses = 5098,
        [Description("您需要告诉我巡检的开始时间、要巡检的内容、每隔多久执行一次，请再重新说话试试吧~")]
        CreationFailed = 5099,
        [Description("当前用户下不存在大模型相关的任务")]
        NoAIData = 5100,
        [Description("没有找到该巡检点")]
        NotFindPoint = 5101,
        [Description("有其他用户占有控制权。会话已被终止")]
        CanNotControl = 5102,
        [Description("当前用户未创建通话通道")]
        NotInStaticShannel = 5103,
        [Description("当前机器人正在对讲或广播中，请稍后再试")]
        StaticShannelHangUp = 5104,
        [Description("当前没有在线的机器人，无法进行广播")]
        NoRobotOnline = 5105,
        [Description("该机器人处于离线状态，无法进行对讲")]
        CallRobotNotOnline = 5106,
        [Description("该机器人处于故障状态，无法进行对讲")]
        CallRobotBroken = 5107,
        [Description("别的用户正在控制该机器人，请稍后再试")]
        ControlChannelHangUp = 5108,
        [Description("请先将机器人暂停或停止之后，再进行控制")]
        ControlStatusError = 5109,
        [Description("该设备信息正在使用中，请先前往巡检点设置页解除绑定后再删除")]
        DeviceBindPoint = 5110,
        [Description("RTSP流为空或者错误")]
        RTSPURLErorr = 5111,
        [Description("自己不能删除自己的账号数据")]
        MyselfNoDelete = 5112,
        [Description("id传入有误或数据库无此数据")]
        IDErrorData = 5113,
        [Description("该检测点下的巡检项名称出现重复")]
        InspectionPointOptionRepea = 5114,
        [Description("当前用户未获取到机器人控制权")]
        NotControlInStaticShannel = 5115,
    }
}
