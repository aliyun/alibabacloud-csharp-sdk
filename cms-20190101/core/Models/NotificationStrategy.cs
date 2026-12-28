// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class NotificationStrategy : TeaModel {
        /// <summary>
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689600000</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sends critical alerts in the production environment to on-call personnel</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The escalation settings.</para>
        /// </summary>
        [NameInMap("EscalationSetting")]
        [Validation(Required=false)]
        public NotificationStrategyEscalationSetting EscalationSetting { get; set; }
        public class NotificationStrategyEscalationSetting : TeaModel {
            /// <summary>
            /// <para>The auto-resolve duration in minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("AutoResolveMin")]
            [Validation(Required=false)]
            public long? AutoResolveMin { get; set; }

            /// <summary>
            /// <para>The custom notification channels.</para>
            /// </summary>
            [NameInMap("CustomChannels")]
            [Validation(Required=false)]
            public List<NotificationStrategyEscalationSettingCustomChannels> CustomChannels { get; set; }
            public class NotificationStrategyEscalationSettingCustomChannels : TeaModel {
                /// <summary>
                /// <para>The channel type.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MAIL</para>
                /// </summary>
                [NameInMap("ChannelType")]
                [Validation(Required=false)]
                public string ChannelType { get; set; }

                /// <summary>
                /// <para>The severity list.</para>
                /// </summary>
                [NameInMap("Severities")]
                [Validation(Required=false)]
                public List<string> Severities { get; set; }

                /// <summary>
                /// <para>The UUID of the notification template.</para>
                /// 
                /// <b>Example:</b>
                /// <para>811cd1300d02443daf6802fd11700002</para>
                /// </summary>
                [NameInMap("TemplateUuid")]
                [Validation(Required=false)]
                public string TemplateUuid { get; set; }

            }

            /// <summary>
            /// <para>The minimum escalation level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CRITICAL</para>
            /// </summary>
            [NameInMap("EscalationLevel")]
            [Validation(Required=false)]
            public string EscalationLevel { get; set; }

            /// <summary>
            /// <para>The UUID of the escalation rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3b59e0423b444d729f8e2a1bc4400001</para>
            /// </summary>
            [NameInMap("EscalationUuid")]
            [Validation(Required=false)]
            public string EscalationUuid { get; set; }

            /// <summary>
            /// <para>The data range.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GROUPPED</para>
            /// </summary>
            [NameInMap("Range")]
            [Validation(Required=false)]
            public string Range { get; set; }

            /// <summary>
            /// <para>The retrigger interval in minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("RetriggerMin")]
            [Validation(Required=false)]
            public long? RetriggerMin { get; set; }

        }

        /// <summary>
        /// <para>The filter settings.</para>
        /// </summary>
        [NameInMap("FilterSetting")]
        [Validation(Required=false)]
        public NotificationStrategyFilterSetting FilterSetting { get; set; }
        public class NotificationStrategyFilterSetting : TeaModel {
            /// <summary>
            /// <para>The blacklist.</para>
            /// </summary>
            [NameInMap("BlackList")]
            [Validation(Required=false)]
            public List<List<NotificationStrategyFilterSettingBlackList>> BlackList { get; set; }
            public class NotificationStrategyFilterSettingBlackList : TeaModel {
                /// <summary>
                /// <para>The filter field.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>severity</para>
                /// </summary>
                [NameInMap("Field")]
                [Validation(Required=false)]
                public string Field { get; set; }

                /// <summary>
                /// <para>The filter type.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>EQ</para>
                /// </summary>
                [NameInMap("Op")]
                [Validation(Required=false)]
                public string Op { get; set; }

                /// <summary>
                /// <para>The filter data.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>INFO</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The whitelist.</para>
            /// </summary>
            [NameInMap("WhiteList")]
            [Validation(Required=false)]
            public List<List<NotificationStrategyFilterSettingWhiteList>> WhiteList { get; set; }
            public class NotificationStrategyFilterSettingWhiteList : TeaModel {
                /// <summary>
                /// <para>The filter field.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>severity</para>
                /// </summary>
                [NameInMap("Field")]
                [Validation(Required=false)]
                public string Field { get; set; }

                /// <summary>
                /// <para>The filter type.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>EQ</para>
                /// </summary>
                [NameInMap("Op")]
                [Validation(Required=false)]
                public string Op { get; set; }

                /// <summary>
                /// <para>The filter data.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CRITICAL</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

        }

        /// <summary>
        /// <para>The grouping settings.</para>
        /// </summary>
        [NameInMap("GroupingSetting")]
        [Validation(Required=false)]
        public NotificationStrategyGroupingSetting GroupingSetting { get; set; }
        public class NotificationStrategyGroupingSetting : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable direct forwarding of raw alert data.</para>
            /// </summary>
            [NameInMap("EnableRawAlertDispatching")]
            [Validation(Required=false)]
            public bool? EnableRawAlertDispatching { get; set; }

            /// <summary>
            /// <para>The grouping items.</para>
            /// </summary>
            [NameInMap("GroupingItems")]
            [Validation(Required=false)]
            public List<NotificationStrategyGroupingSettingGroupingItems> GroupingItems { get; set; }
            public class NotificationStrategyGroupingSettingGroupingItems : TeaModel {
                /// <summary>
                /// <para>The grouping keys.</para>
                /// </summary>
                [NameInMap("Keys")]
                [Validation(Required=false)]
                public List<string> Keys { get; set; }

                /// <summary>
                /// <para>The grouping type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CONTENT</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The check period in minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("PeriodMin")]
            [Validation(Required=false)]
            public int? PeriodMin { get; set; }

            /// <summary>
            /// <para>The silence duration in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("SilenceSec")]
            [Validation(Required=false)]
            public int? SilenceSec { get; set; }

            /// <summary>
            /// <para>The number of triggers.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Times")]
            [Validation(Required=false)]
            public int? Times { get; set; }

        }

        /// <summary>
        /// <para>The name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Production environment alert notification</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The associated product.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cms</para>
        /// </summary>
        [NameInMap("Product")]
        [Validation(Required=false)]
        public string Product { get; set; }

        /// <summary>
        /// <para>The push settings.</para>
        /// </summary>
        [NameInMap("PushingSetting")]
        [Validation(Required=false)]
        public NotificationStrategyPushingSetting PushingSetting { get; set; }
        public class NotificationStrategyPushingSetting : TeaModel {
            /// <summary>
            /// <para>The push message format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>LEGACY</para>
            /// </summary>
            [NameInMap("PushingDataFormat")]
            [Validation(Required=false)]
            public string PushingDataFormat { get; set; }

            /// <summary>
            /// <para>The data range.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RAW</para>
            /// </summary>
            [NameInMap("Range")]
            [Validation(Required=false)]
            public string Range { get; set; }

            /// <summary>
            /// <para>The list of push target UUIDs.</para>
            /// </summary>
            [NameInMap("TargetUuids")]
            [Validation(Required=false)]
            public List<string> TargetUuids { get; set; }

            /// <summary>
            /// <para>The UUID of the template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>315bf288b63c469a868401e50de00003</para>
            /// </summary>
            [NameInMap("TemplateUuid")]
            [Validation(Required=false)]
            public string TemplateUuid { get; set; }

        }

        /// <summary>
        /// <para>The routing settings.</para>
        /// </summary>
        [NameInMap("RouteSetting")]
        [Validation(Required=false)]
        public NotificationStrategyRouteSetting RouteSetting { get; set; }
        public class NotificationStrategyRouteSetting : TeaModel {
            /// <summary>
            /// <para>The list of routing branches.</para>
            /// </summary>
            [NameInMap("Routes")]
            [Validation(Required=false)]
            public List<NotificationStrategyRouteSettingRoutes> Routes { get; set; }
            public class NotificationStrategyRouteSettingRoutes : TeaModel {
                /// <summary>
                /// <para>The routing conditions.</para>
                /// </summary>
                [NameInMap("Conditions")]
                [Validation(Required=false)]
                public List<NotificationStrategyRouteSettingRoutesConditions> Conditions { get; set; }
                public class NotificationStrategyRouteSettingRoutesConditions : TeaModel {
                    /// <summary>
                    /// <para>The field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>severity</para>
                    /// </summary>
                    [NameInMap("Field")]
                    [Validation(Required=false)]
                    public string Field { get; set; }

                    /// <summary>
                    /// <para>The comparison operator.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>EQ</para>
                    /// </summary>
                    [NameInMap("Op")]
                    [Validation(Required=false)]
                    public string Op { get; set; }

                    /// <summary>
                    /// <para>The comparison value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CRITICAL</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The route notification configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>40598c7555df49a38f89494911c00004</para>
                /// </summary>
                [NameInMap("EscalationUuid")]
                [Validation(Required=false)]
                public string EscalationUuid { get; set; }

            }

        }

        /// <summary>
        /// <para>The update time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735776000000</para>
        /// </summary>
        [NameInMap("UpdateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

        /// <summary>
        /// <para>The user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789012****</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The universally unique identifier (UUID) of the notification policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a85cf0de7b5042cf91e368c97b026be4</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
