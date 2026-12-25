// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class NotifyStrategyForSNSModify : TeaModel {
        [NameInMap("customTemplateEntries")]
        [Validation(Required=false)]
        public List<NotifyStrategyForSNSModifyCustomTemplateEntries> CustomTemplateEntries { get; set; }
        public class NotifyStrategyForSNSModifyCustomTemplateEntries : TeaModel {
            [NameInMap("targetType")]
            [Validation(Required=false)]
            public string TargetType { get; set; }

            [NameInMap("templateUuid")]
            [Validation(Required=false)]
            public string TemplateUuid { get; set; }

        }

        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        [NameInMap("enableIncidentManagement")]
        [Validation(Required=false)]
        public bool? EnableIncidentManagement { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("groupingSetting")]
        [Validation(Required=false)]
        public NotifyStrategyForSNSModifyGroupingSetting GroupingSetting { get; set; }
        public class NotifyStrategyForSNSModifyGroupingSetting : TeaModel {
            [NameInMap("groupingKeys")]
            [Validation(Required=false)]
            public List<string> GroupingKeys { get; set; }

            [NameInMap("periodMin")]
            [Validation(Required=false)]
            public int? PeriodMin { get; set; }

            [NameInMap("silenceSec")]
            [Validation(Required=false)]
            public int? SilenceSec { get; set; }

            [NameInMap("times")]
            [Validation(Required=false)]
            public int? Times { get; set; }

        }

        [NameInMap("ignoreRestoredNotification")]
        [Validation(Required=false)]
        public bool? IgnoreRestoredNotification { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("routes")]
        [Validation(Required=false)]
        public List<NotifyStrategyForSNSModifyRoutes> Routes { get; set; }
        public class NotifyStrategyForSNSModifyRoutes : TeaModel {
            [NameInMap("channels")]
            [Validation(Required=false)]
            public List<NotifyStrategyForSNSModifyRoutesChannels> Channels { get; set; }
            public class NotifyStrategyForSNSModifyRoutesChannels : TeaModel {
                /// <summary>
                /// <para>通知渠道类型，必须为以下大写枚举值之一：DING（钉钉机器人）、WEIXIN（企业微信机器人）、FEISHU（飞书机器人）、SLACK、TEAMS、WEBHOOK（自定义 Webhook）、CONTACT（联系人，需配合 enabledSubChannels 指定子渠道）、GROUP（联系人组）、DUTY（值班表）、DING_COOL_APP（钉钉酷应用）。注意：不支持 EMAIL/SMS 等小写值，邮件/短信/电话通知请使用 channelType=CONTACT 并在 enabledSubChannels 中指定 EMAIL/SMS/VOICE。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>WEBHOOK</para>
                /// </summary>
                [NameInMap("channelType")]
                [Validation(Required=false)]
                public string ChannelType { get; set; }

                /// <summary>
                /// <para>仅当 channelType 为 CONTACT/GROUP/DUTY 时必填。可选值：EMAIL（邮件）、SMS（短信）、VOICE（电话）、DING（钉钉工作通知）、WEIXIN（企微消息）、FEISHU（飞书消息）、WEBHOOK。例如要邮件+短信通知联系人，设 channelType=CONTACT, enabledSubChannels=[&quot;EMAIL&quot;,&quot;SMS&quot;]。其他 channelType（如 WEBHOOK/DING）无需设置此字段。</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;EMAIL&quot;,&quot;SMS&quot;]</para>
                /// </summary>
                [NameInMap("enabledSubChannels")]
                [Validation(Required=false)]
                public List<string> EnabledSubChannels { get; set; }

                /// <summary>
                /// <para>接收方标识列表。WEBHOOK 类型填 webhook uuid；DING/WEIXIN/FEISHU 填机器人 uuid；CONTACT 填联系人 ID；GROUP 填联系人组 ID；DUTY 填排班 uuid。至少一个元素。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;my-webhook-uuid&quot;]</para>
                /// </summary>
                [NameInMap("receivers")]
                [Validation(Required=false)]
                public List<string> Receivers { get; set; }

            }

            [NameInMap("digitalEmployeeName")]
            [Validation(Required=false)]
            public string DigitalEmployeeName { get; set; }

            /// <summary>
            /// <para>通知生效时间段设置，定义在哪些天的哪个时间范围内发送通知</para>
            /// </summary>
            [NameInMap("effectTimeRange")]
            [Validation(Required=false)]
            public NotifyStrategyForSNSModifyRoutesEffectTimeRange EffectTimeRange { get; set; }
            public class NotifyStrategyForSNSModifyRoutesEffectTimeRange : TeaModel {
                /// <summary>
                /// <para>一周中哪几天生效，数组元素取值范围 0-6（0=周日，1=周一，2=周二...6=周六）。注意：不支持 7，最大值为 6。全周生效示例：[0,1,2,3,4,5,6]；仅工作日：[1,2,3,4,5]</para>
                /// 
                /// <b>Example:</b>
                /// <para>[0,1,2,3,4,5,6]</para>
                /// </summary>
                [NameInMap("dayInWeek")]
                [Validation(Required=false)]
                public List<int?> DayInWeek { get; set; }

                /// <summary>
                /// <para>当天结束时间，从00:00起的分钟数，范围 0-1439（23*60+59=1439 表示 23:59）</para>
                /// 
                /// <b>Example:</b>
                /// <para>1439</para>
                /// </summary>
                [NameInMap("endTimeInMinute")]
                [Validation(Required=false)]
                public int? EndTimeInMinute { get; set; }

                /// <summary>
                /// <para>当天开始时间，从00:00起的分钟数，范围 0-1439（0 表示 00:00）</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("startTimeInMinute")]
                [Validation(Required=false)]
                public int? StartTimeInMinute { get; set; }

                /// <summary>
                /// <para>IANA 时区标识，如 Asia/Shanghai、America/Los_Angeles</para>
                /// 
                /// <b>Example:</b>
                /// <para>Asia/Shanghai</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

            }

            [NameInMap("enableRca")]
            [Validation(Required=false)]
            public bool? EnableRca { get; set; }

            [NameInMap("filterSetting")]
            [Validation(Required=false)]
            public NotifyStrategyForSNSModifyRoutesFilterSetting FilterSetting { get; set; }
            public class NotifyStrategyForSNSModifyRoutesFilterSetting : TeaModel {
                [NameInMap("conditions")]
                [Validation(Required=false)]
                public List<NotifyStrategyForSNSModifyRoutesFilterSettingConditions> Conditions { get; set; }
                public class NotifyStrategyForSNSModifyRoutesFilterSettingConditions : TeaModel {
                    [NameInMap("field")]
                    [Validation(Required=false)]
                    public string Field { get; set; }

                    [NameInMap("op")]
                    [Validation(Required=false)]
                    public string Op { get; set; }

                    [NameInMap("value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                [NameInMap("expression")]
                [Validation(Required=false)]
                public string Expression { get; set; }

                [NameInMap("relation")]
                [Validation(Required=false)]
                public string Relation { get; set; }

            }

            [NameInMap("severities")]
            [Validation(Required=false)]
            public List<string> Severities { get; set; }

        }

    }

}
