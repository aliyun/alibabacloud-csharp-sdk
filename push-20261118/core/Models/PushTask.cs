// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Push20261118.Models
{
    public class PushTask : TeaModel {
        /// <summary>
        /// <para>推送任务的执行方式。取值：PUSH_IMMEDIATELY（立即推送）、SCHEDULED_PUSH（定时推送）、CREATE_CONTINUOUS_PUSH（创建持续推送任务）、CONTINUOUS_PUSH（持续推送追加目标）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUSH_IMMEDIATELY</para>
        /// </summary>
        [NameInMap("Action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>应用内透传消息配置，送达终端后由客户端 SDK 回调应用逻辑，系统不自动弹出通知栏。</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public PushTaskMessage Message { get; set; }
        public class PushTaskMessage : TeaModel {
            /// <summary>
            /// <para>应用内透传消息的正文或自定义业务 JSON 字符串。</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;orderId&quot;:&quot;202612010001&quot;}</para>
            /// </summary>
            [NameInMap("Body")]
            [Validation(Required=false)]
            public string Body { get; set; }

            /// <summary>
            /// <para>应用内透传消息的标题文本。</para>
            /// 
            /// <b>Example:</b>
            /// <para>订单状态变更</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>系统通知栏展示文案及 iOS、Android 各平台扩展参数。</para>
        /// </summary>
        [NameInMap("Notification")]
        [Validation(Required=false)]
        public PushTaskNotification Notification { get; set; }
        public class PushTaskNotification : TeaModel {
            /// <summary>
            /// <para>Android 平台通知栏展示样式、角标及各通道行为配置。</para>
            /// </summary>
            [NameInMap("Android")]
            [Validation(Required=false)]
            public PushTaskNotificationAndroid Android { get; set; }
            public class PushTaskNotificationAndroid : TeaModel {
                /// <summary>
                /// <para>华为等厂商桌面更新应用角标时关联的应用主入口 Activity 类名。</para>
                /// 
                /// <b>Example:</b>
                /// <para>com.example.app.MainActivity</para>
                /// </summary>
                [NameInMap("BadgeActivity")]
                [Validation(Required=false)]
                public string BadgeActivity { get; set; }

                /// <summary>
                /// <para>在 Android 桌面应用图标当前角标数基础上累加的数值。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("BadgeAddNum")]
                [Validation(Required=false)]
                public int? BadgeAddNum { get; set; }

                /// <summary>
                /// <para>直接设置 Android 桌面应用图标角标显示的数字。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("BadgeSetNum")]
                [Validation(Required=false)]
                public int? BadgeSetNum { get; set; }

                /// <summary>
                /// <para>Android 8.0 及以上客户端注册的 NotificationChannel ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>default_channel</para>
                /// </summary>
                [NameInMap("ChannelId")]
                [Validation(Required=false)]
                public string ChannelId { get; set; }

                /// <summary>
                /// <para>随通知传递给 Android 客户端的自定义键值 JSON 对象字符串。</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;page&quot;:&quot;detail&quot;,&quot;id&quot;:&quot;1001&quot;}</para>
                /// </summary>
                [NameInMap("ExtParameters")]
                [Validation(Required=false)]
                public string ExtParameters { get; set; }

                /// <summary>
                /// <para>Android 通知栏归组展示的分组标识。</para>
                /// 
                /// <b>Example:</b>
                /// <para>group_order</para>
                /// </summary>
                [NameInMap("GroupId")]
                [Validation(Required=false)]
                public string GroupId { get; set; }

                /// <summary>
                /// <para>Android 通知栏右侧大图标（LargeIcon）的 HTTPS 地址。</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/thumb.png">https://example.com/thumb.png</a></para>
                /// </summary>
                [NameInMap("ImageUrl")]
                [Validation(Required=false)]
                public string ImageUrl { get; set; }

                /// <summary>
                /// <para>当 RenderStyle 为 MULTI_LINE 时通知栏逐行展示的文本列表。</para>
                /// </summary>
                [NameInMap("InboxContent")]
                [Validation(Required=false)]
                public List<string> InboxContent { get; set; }

                /// <summary>
                /// <para>Android 客户端 res/raw 目录下预置的自定义提示音资源名。</para>
                /// 
                /// <b>Example:</b>
                /// <para>notify_sound</para>
                /// </summary>
                [NameInMap("Music")]
                [Validation(Required=false)]
                public string Music { get; set; }

                /// <summary>
                /// <para>Android 客户端通知栏消息 ID，相同 ID 的新通知会覆盖旧通知。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1001</para>
                /// </summary>
                [NameInMap("NotifyId")]
                [Validation(Required=false)]
                public int? NotifyId { get; set; }

                /// <summary>
                /// <para>针对自有长连（Accs）及各 Android 厂商通道的高级差异化参数。</para>
                /// </summary>
                [NameInMap("Options")]
                [Validation(Required=false)]
                public PushTaskNotificationAndroidOptions Options { get; set; }
                public class PushTaskNotificationAndroidOptions : TeaModel {
                    /// <summary>
                    /// <para>Android 自有长连通道在线下发通知时的点击行为与提醒参数。</para>
                    /// </summary>
                    [NameInMap("Accs")]
                    [Validation(Required=false)]
                    public PushTaskNotificationAndroidOptionsAccs Accs { get; set; }
                    public class PushTaskNotificationAndroidOptionsAccs : TeaModel {
                        /// <summary>
                        /// <para>客户端 SDK 本地注册的自定义通知栏布局编号。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("CustomStyle")]
                        [Validation(Required=false)]
                        public int? CustomStyle { get; set; }

                        /// <summary>
                        /// <para>通知到达时的设备提醒方式：VIBRATE（震动）、SOUND（铃声）、BOTH（震动加铃声）、NONE（静音）。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>BOTH</para>
                        /// </summary>
                        [NameInMap("NotifyType")]
                        [Validation(Required=false)]
                        public string NotifyType { get; set; }

                        /// <summary>
                        /// <para>当 OpenType 为 ACTIVITY 时拉起的客户端完整 Activity 类名。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>com.example.app.DetailActivity</para>
                        /// </summary>
                        [NameInMap("OpenActivity")]
                        [Validation(Required=false)]
                        public string OpenActivity { get; set; }

                        /// <summary>
                        /// <para>点击通知后的打开方式：APPLICATION（打开应用）、ACTIVITY（打开页面）、URL（打开链接）、NONE（无动作）。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>APPLICATION</para>
                        /// </summary>
                        [NameInMap("OpenType")]
                        [Validation(Required=false)]
                        public string OpenType { get; set; }

                        /// <summary>
                        /// <para>当 OpenType 为 URL 时跳转的 HTTP 或 HTTPS 网页地址。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="https://example.com/detail">https://example.com/detail</a></para>
                        /// </summary>
                        [NameInMap("OpenUrl")]
                        [Validation(Required=false)]
                        public string OpenUrl { get; set; }

                        /// <summary>
                        /// <para>Android 通知优先级，取值范围 -2 至 2。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("Priority")]
                        [Validation(Required=false)]
                        public int? Priority { get; set; }

                        /// <summary>
                        /// <para>客户端通知按会话聚合分组的标识。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>thread_1001</para>
                        /// </summary>
                        [NameInMap("ThreadId")]
                        [Validation(Required=false)]
                        public string ThreadId { get; set; }

                    }

                    /// <summary>
                    /// <para>荣耀 Push 厂商通道专属分类配置。</para>
                    /// </summary>
                    [NameInMap("Honor")]
                    [Validation(Required=false)]
                    public PushTaskNotificationAndroidOptionsHonor Honor { get; set; }
                    public class PushTaskNotificationAndroidOptionsHonor : TeaModel {
                        /// <summary>
                        /// <para>荣耀通知重要度分类：0（资讯营销类）、1（服务与通讯类）。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Importance")]
                        [Validation(Required=false)]
                        public int? Importance { get; set; }

                    }

                    /// <summary>
                    /// <para>华为 HMS Push 厂商通道专属分类、回执与实况窗配置。</para>
                    /// </summary>
                    [NameInMap("Huawei")]
                    [Validation(Required=false)]
                    public PushTaskNotificationAndroidOptionsHuawei Huawei { get; set; }
                    public class PushTaskNotificationAndroidOptionsHuawei : TeaModel {
                        /// <summary>
                        /// <para>华为通知业务形态：0（普通通知消息）、1（实况窗消息）。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("BusinessType")]
                        [Validation(Required=false)]
                        public int? BusinessType { get; set; }

                        /// <summary>
                        /// <para>华为推送特殊权益消息自分类标识，如 IM、VOIP、TRAVEL 等。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>IM</para>
                        /// </summary>
                        [NameInMap("Category")]
                        [Validation(Required=false)]
                        public string Category { get; set; }

                        /// <summary>
                        /// <para>华为消息分类级别：0（资讯营销类）、1（服务与通讯类）。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Importance")]
                        [Validation(Required=false)]
                        public int? Importance { get; set; }

                        /// <summary>
                        /// <para>华为实况窗通知原始 JSON 字符串负载。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;event&quot;:&quot;DELIVERY&quot;,&quot;status&quot;:1}</para>
                        /// </summary>
                        [NameInMap("LiveNotificationPayload")]
                        [Validation(Required=false)]
                        public string LiveNotificationPayload { get; set; }

                        /// <summary>
                        /// <para>华为推送控制台配置的下行消息回执项目 ID。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>hw_receipt_01</para>
                        /// </summary>
                        [NameInMap("ReceiptId")]
                        [Validation(Required=false)]
                        public string ReceiptId { get; set; }

                        /// <summary>
                        /// <para>华为通道投递紧急度级别，支持 HIGH 与 NORMAL。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>NORMAL</para>
                        /// </summary>
                        [NameInMap("Urgency")]
                        [Validation(Required=false)]
                        public string Urgency { get; set; }

                    }

                    /// <summary>
                    /// <para>OPPO Push 厂商通道专属分类、私信模板与流体云配置。</para>
                    /// </summary>
                    [NameInMap("Oppo")]
                    [Validation(Required=false)]
                    public PushTaskNotificationAndroidOptionsOppo Oppo { get; set; }
                    public class PushTaskNotificationAndroidOptionsOppo : TeaModel {
                        /// <summary>
                        /// <para>OPPO 通道消息分类标识，如 IM、ACCOUNT、ORDER、CONTENT 等。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>IM</para>
                        /// </summary>
                        [NameInMap("Category")]
                        [Validation(Required=false)]
                        public string Category { get; set; }

                        /// <summary>
                        /// <para>移除或结束 OPPO 流体云卡片展示的数据 JSON 字符串。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;orderId&quot;:&quot;202612010001&quot;}</para>
                        /// </summary>
                        [NameInMap("DeleteIntentData")]
                        [Validation(Required=false)]
                        public string DeleteIntentData { get; set; }

                        /// <summary>
                        /// <para>OPPO 流体云智能服务意图配置 JSON 字符串。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;intent&quot;:&quot;ORDER_STATUS&quot;}</para>
                        /// </summary>
                        [NameInMap("IntelligentIntent")]
                        [Validation(Required=false)]
                        public string IntelligentIntent { get; set; }

                        /// <summary>
                        /// <para>OPPO 通知提醒方式等级：1（通知栏）、2（通知栏与锁屏）、16（横幅震动铃声强提醒）。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("NotifyLevel")]
                        [Validation(Required=false)]
                        public long? NotifyLevel { get; set; }

                        /// <summary>
                        /// <para>OPPO 私信模板正文变量替换 JSON 对象字符串。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;contentVar&quot;:&quot;包裹已派送&quot;}</para>
                        /// </summary>
                        [NameInMap("PrivateContentParameters")]
                        [Validation(Required=false)]
                        public string PrivateContentParameters { get; set; }

                        /// <summary>
                        /// <para>OPPO 开放平台申请通过的私信模板 ID。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>oppo_tpl_1001</para>
                        /// </summary>
                        [NameInMap("PrivateMsgTemplateId")]
                        [Validation(Required=false)]
                        public string PrivateMsgTemplateId { get; set; }

                        /// <summary>
                        /// <para>OPPO 私信模板标题变量替换 JSON 对象字符串。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;titleVar&quot;:&quot;提醒&quot;}</para>
                        /// </summary>
                        [NameInMap("PrivateTitleParameters")]
                        [Validation(Required=false)]
                        public string PrivateTitleParameters { get; set; }

                    }

                }

                /// <summary>
                /// <para>当 RenderStyle 为 BIG_PICTURE 时展示的大图 HTTPS 地址。</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/banner.jpg">https://example.com/banner.jpg</a></para>
                /// </summary>
                [NameInMap("PictureUrl")]
                [Validation(Required=false)]
                public string PictureUrl { get; set; }

                /// <summary>
                /// <para>Android 通知栏渲染样式，支持 NORMAL、BIG_TEXT、BIG_PICTURE、MULTI_LINE。</para>
                /// 
                /// <b>Example:</b>
                /// <para>NORMAL</para>
                /// </summary>
                [NameInMap("RenderStyle")]
                [Validation(Required=false)]
                public string RenderStyle { get; set; }

                /// <summary>
                /// <para>是否将该通知标记为厂商通道测试消息。</para>
                /// </summary>
                [NameInMap("TestMessage")]
                [Validation(Required=false)]
                public bool? TestMessage { get; set; }

                /// <summary>
                /// <para>Android 离线厂商通道点击通知时唤起的客户端 Activity 完整类名。</para>
                /// 
                /// <b>Example:</b>
                /// <para>com.example.app.PopupPushActivity</para>
                /// </summary>
                [NameInMap("VendorChannelActivity")]
                [Validation(Required=false)]
                public string VendorChannelActivity { get; set; }

            }

            /// <summary>
            /// <para>客户端系统通知栏展示的正文内容。</para>
            /// 
            /// <b>Example:</b>
            /// <para>您有一条新的系统通知，请点击查看。</para>
            /// </summary>
            [NameInMap("Body")]
            [Validation(Required=false)]
            public string Body { get; set; }

            /// <summary>
            /// <para>iOS 平台（APNs）通知栏样式、角标、静默推送与实时活动配置。</para>
            /// </summary>
            [NameInMap("Ios")]
            [Validation(Required=false)]
            public PushTaskNotificationIos Ios { get; set; }
            public class PushTaskNotificationIos : TeaModel {
                /// <summary>
                /// <para>iOS 推送目标环境，支持 PRODUCT（生产环境）与 DEV（沙箱开发环境）。</para>
                /// 
                /// <b>Example:</b>
                /// <para>PRODUCT</para>
                /// </summary>
                [NameInMap("ApnsEnv")]
                [Validation(Required=false)]
                public string ApnsEnv { get; set; }

                /// <summary>
                /// <para>设置 iOS 应用图标右上角显示的固定角标数值，0 表示清除角标。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Badge")]
                [Validation(Required=false)]
                public int? Badge { get; set; }

                /// <summary>
                /// <para>是否由服务端自动对该设备的角标计数加 1。</para>
                /// </summary>
                [NameInMap("BadgeAutoIncrement")]
                [Validation(Required=false)]
                public bool? BadgeAutoIncrement { get; set; }

                /// <summary>
                /// <para>关联客户端注册的 UNNotificationCategory 标识，用于展示快捷交互按钮。</para>
                /// 
                /// <b>Example:</b>
                /// <para>ORDER_CATEGORY</para>
                /// </summary>
                [NameInMap("Category")]
                [Validation(Required=false)]
                public string Category { get; set; }

                /// <summary>
                /// <para>对应 APNs apns-collapse-id 请求头，相同标识的新通知会替换通知栏中的旧通知。</para>
                /// 
                /// <b>Example:</b>
                /// <para>collapse_order_1001</para>
                /// </summary>
                [NameInMap("CollapseId")]
                [Validation(Required=false)]
                public string CollapseId { get; set; }

                /// <summary>
                /// <para>随 APNs 载荷下发给客户端的自定义键值对，格式为 JSON 对象字符串。</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;route&quot;:&quot;/order/1001&quot;}</para>
                /// </summary>
                [NameInMap("ExtParameters")]
                [Validation(Required=false)]
                public string ExtParameters { get; set; }

                /// <summary>
                /// <para>iOS 15 及以上通知中断级别，支持 passive、active、time-sensitive、critical。</para>
                /// 
                /// <b>Example:</b>
                /// <para>active</para>
                /// </summary>
                [NameInMap("InterruptionLevel")]
                [Validation(Required=false)]
                public string InterruptionLevel { get; set; }

                /// <summary>
                /// <para>iOS 锁屏与灵动岛实时活动（Live Activity）推送配置。</para>
                /// </summary>
                [NameInMap("LiveActivity")]
                [Validation(Required=false)]
                public PushTaskNotificationIosLiveActivity LiveActivity { get; set; }
                public class PushTaskNotificationIosLiveActivity : TeaModel {
                    /// <summary>
                    /// <para>创建实时活动（start）时传入的静态属性 JSON 对象字符串。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;merchantName&quot;:&quot;EMAS Store&quot;}</para>
                    /// </summary>
                    [NameInMap("Attributes")]
                    [Validation(Required=false)]
                    public string Attributes { get; set; }

                    /// <summary>
                    /// <para>客户端定义的 ActivityAttributes 结构体名称，创建实时活动（start）时使用。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>OrderDeliveryAttributes</para>
                    /// </summary>
                    [NameInMap("AttributesType")]
                    [Validation(Required=false)]
                    public string AttributesType { get; set; }

                    /// <summary>
                    /// <para>更新或结束实时活动时的动态状态（content-state）JSON 对象字符串。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;status&quot;:&quot;DELIVERING&quot;,&quot;etaMinutes&quot;:15}</para>
                    /// </summary>
                    [NameInMap("ContentState")]
                    [Validation(Required=false)]
                    public string ContentState { get; set; }

                    /// <summary>
                    /// <para>结束实时活动后从锁屏界面自动移除的 Unix 秒级时间戳。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1796198400</para>
                    /// </summary>
                    [NameInMap("DismissalDate")]
                    [Validation(Required=false)]
                    public long? DismissalDate { get; set; }

                    /// <summary>
                    /// <para>实时活动生命周期事件类型，支持 start（创建）、update（更新）、end（结束）。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>update</para>
                    /// </summary>
                    [NameInMap("Event")]
                    [Validation(Required=false)]
                    public string Event { get; set; }

                    /// <summary>
                    /// <para>标识单个实时活动实例的业务唯一 ID。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>la_order_1001</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>标记当前实时活动状态已陈旧的 Unix 秒级时间戳。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1796194800</para>
                    /// </summary>
                    [NameInMap("StaleDate")]
                    [Validation(Required=false)]
                    public long? StaleDate { get; set; }

                }

                /// <summary>
                /// <para>iOS 通知到达时播放的提示音文件名，默认系统提示音填 default。</para>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("Music")]
                [Validation(Required=false)]
                public string Music { get; set; }

                /// <summary>
                /// <para>是否开启 Notification Service Extension（mutable-content=1）以支持客户端富媒体处理。</para>
                /// </summary>
                [NameInMap("Mutable")]
                [Validation(Required=false)]
                public bool? Mutable { get; set; }

                /// <summary>
                /// <para>iOS 15 及以上通知摘要排序权重评分，取值范围 0.0 至 1.0。</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.8</para>
                /// </summary>
                [NameInMap("RelevanceScore")]
                [Validation(Required=false)]
                public double? RelevanceScore { get; set; }

                /// <summary>
                /// <para>是否发送 APNs 静默后台通知（content-available=1）。</para>
                /// </summary>
                [NameInMap("Silent")]
                [Validation(Required=false)]
                public bool? Silent { get; set; }

                /// <summary>
                /// <para>iOS 通知栏标题下方展示的副标题文本。</para>
                /// 
                /// <b>Example:</b>
                /// <para>物流动态</para>
                /// </summary>
                [NameInMap("Subtitle")]
                [Validation(Required=false)]
                public string Subtitle { get; set; }

                /// <summary>
                /// <para>iOS 通知中心按会话聚合分组展示的 thread-id。</para>
                /// 
                /// <b>Example:</b>
                /// <para>thread_chat_1001</para>
                /// </summary>
                [NameInMap("ThreadId")]
                [Validation(Required=false)]
                public string ThreadId { get; set; }

            }

            /// <summary>
            /// <para>客户端系统通知栏展示的主标题。</para>
            /// 
            /// <b>Example:</b>
            /// <para>新消息提醒</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>推送通道范围、定时与过期时间及批次号配置。</para>
        /// </summary>
        [NameInMap("Options")]
        [Validation(Required=false)]
        public PushTaskOptions Options { get; set; }
        public class PushTaskOptions : TeaModel {
            /// <summary>
            /// <para>推送任务与离线缓存消息的绝对过期时间，支持 UTC ISO-8601 时间格式或毫秒时间戳字符串。</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-04T12:00:00Z</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public string ExpireTime { get; set; }

            /// <summary>
            /// <para>调用方自定义的业务任务批次追踪标识。</para>
            /// 
            /// <b>Example:</b>
            /// <para>promo_20261201_01</para>
            /// </summary>
            [NameInMap("JobKey")]
            [Validation(Required=false)]
            public string JobKey { get; set; }

            /// <summary>
            /// <para>可选的自定义正整数消息标识，未指定时由服务端自动生成。</para>
            /// 
            /// <b>Example:</b>
            /// <para>500001</para>
            /// </summary>
            [NameInMap("MessageId")]
            [Validation(Required=false)]
            public long? MessageId { get; set; }

            /// <summary>
            /// <para>定时推送任务的计划触发时间，支持 UTC ISO-8601 时间格式或毫秒时间戳字符串。</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T12:00:00Z</para>
            /// </summary>
            [NameInMap("PushTime")]
            [Validation(Required=false)]
            public string PushTime { get; set; }

            /// <summary>
            /// <para>当通知内容超出厂商或 APNs 字节上限时是否自动截断正文。</para>
            /// </summary>
            [NameInMap("Trim")]
            [Validation(Required=false)]
            public bool? Trim { get; set; }

            /// <summary>
            /// <para>限定允许使用的推送通道，多个通道以英文逗号分隔，如 FCM,HUAWEI,APNS,LINK。</para>
            /// 
            /// <b>Example:</b>
            /// <para>FCM,HUAWEI,LINK</para>
            /// </summary>
            [NameInMap("UseChannels")]
            [Validation(Required=false)]
            public string UseChannels { get; set; }

        }

        /// <summary>
        /// <para>推送目标设备或人群的筛选条件。</para>
        /// </summary>
        [NameInMap("Target")]
        [Validation(Required=false)]
        public PushTaskTarget Target { get; set; }
        public class PushTaskTarget : TeaModel {
            /// <summary>
            /// <para>目标设备的操作系统平台，支持 ANDROID、IOS、ALL。</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALL</para>
            /// </summary>
            [NameInMap("Platform")]
            [Validation(Required=false)]
            public string Platform { get; set; }

            /// <summary>
            /// <para>目标维度类型，支持 DEVICE（按设备）、ACCOUNT（按账号）、TAG（按标签）、ALL（全量设备）、FILE（按上传文件，当前支持 DEVICE,<fileKey>）等。</para>
            /// 
            /// <b>Example:</b>
            /// <para>DEVICE</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>目标匹配值。DEVICE 或 ACCOUNT 时为英文逗号分隔标识列表；TAG 时为标签条件；FILE 时为 DEVICE,<fileKey>；ALL 时可留空。</para>
            /// 
            /// <b>Example:</b>
            /// <para>e2b19f0842094578a123456789abcdef</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
