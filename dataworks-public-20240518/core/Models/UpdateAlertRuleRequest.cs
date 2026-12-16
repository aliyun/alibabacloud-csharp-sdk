// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateAlertRuleRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable the alert rule. This parameter is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enabled.</description></item>
        /// <item><description>false: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The ID of the alert rule to update. You can obtain the ID from the PagingInfo.AlertRules[].Id parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListAlertRules">ListAlertRules</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>105412</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The name of the alert rule. This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>collection_name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The alert notification configuration.</para>
        /// </summary>
        [NameInMap("Notification")]
        [Validation(Required=false)]
        public UpdateAlertRuleRequestNotification Notification { get; set; }
        public class UpdateAlertRuleRequestNotification : TeaModel {
            /// <summary>
            /// <para>The list of alert channels.</para>
            /// </summary>
            [NameInMap("Channels")]
            [Validation(Required=false)]
            public List<string> Channels { get; set; }

            /// <summary>
            /// <para>The alert interval. Unit: minutes. Valid values: 5 to 10000.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("IntervalInMinutes")]
            [Validation(Required=false)]
            public int? IntervalInMinutes { get; set; }

            /// <summary>
            /// <para>The maximum number of alerts per calendar day. Valid values: 1 to 10000.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("Maximum")]
            [Validation(Required=false)]
            public int? Maximum { get; set; }

            /// <summary>
            /// <para>The alert recipients.</para>
            /// </summary>
            [NameInMap("Receivers")]
            [Validation(Required=false)]
            public List<UpdateAlertRuleRequestNotificationReceivers> Receivers { get; set; }
            public class UpdateAlertRuleRequestNotificationReceivers : TeaModel {
                /// <summary>
                /// <para>The additional configuration required for the alert recipient. If ReceiverType is set to DingdingUrl, you can set this parameter to <c>{&quot;atAll&quot;:true}</c> to mention all members.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;atAll&quot;:true}</para>
                /// </summary>
                [NameInMap("Extension")]
                [Validation(Required=false)]
                public string Extension { get; set; }

                /// <summary>
                /// <para>The alert recipient type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>AliUid: Alibaba Cloud UID.</description></item>
                /// <item><description>ShiftSchedule: Shift schedule.</description></item>
                /// <item><description>TaskOwner: Node owner. This value applies to custom alerting and event alerting.</description></item>
                /// <item><description>Owner: Owner. This value applies to baseline alerting.</description></item>
                /// <item><description>WebhookUrl: Custom webhook URL.</description></item>
                /// <item><description>DingdingUrl: DingTalk webhook URL.</description></item>
                /// <item><description>FeishuUrl: Lark webhook URL.</description></item>
                /// <item><description>WeixinUrl: WeCom webhook URL.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>TaskOwner</para>
                /// </summary>
                [NameInMap("ReceiverType")]
                [Validation(Required=false)]
                public string ReceiverType { get; set; }

                /// <summary>
                /// <para>The values of the alert recipients.</para>
                /// </summary>
                [NameInMap("ReceiverValues")]
                [Validation(Required=false)]
                public List<string> ReceiverValues { get; set; }

            }

            /// <summary>
            /// <para>The end time of the alert silence period. Use the 24-hour clock. Format: <c>HH:mm</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23:00</para>
            /// </summary>
            [NameInMap("SilenceEndTime")]
            [Validation(Required=false)]
            public string SilenceEndTime { get; set; }

            /// <summary>
            /// <para>The start time of the alert silence period. Use the 24-hour clock. Format: <c>HH:mm</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>22:00</para>
            /// </summary>
            [NameInMap("SilenceStartTime")]
            [Validation(Required=false)]
            public string SilenceStartTime { get; set; }

        }

        /// <summary>
        /// <para>The UID of the Alibaba Cloud account of the alert rule owner. This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>193379****</para>
        /// </summary>
        [NameInMap("Owner")]
        [Validation(Required=false)]
        public string Owner { get; set; }

        /// <summary>
        /// <para>The condition that triggers the alert. This parameter is required.</para>
        /// </summary>
        [NameInMap("TriggerCondition")]
        [Validation(Required=false)]
        public UpdateAlertRuleRequestTriggerCondition TriggerCondition { get; set; }
        public class UpdateAlertRuleRequestTriggerCondition : TeaModel {
            /// <summary>
            /// <para>The extension information. This parameter is required for specific trigger conditions.</para>
            /// </summary>
            [NameInMap("Extension")]
            [Validation(Required=false)]
            public UpdateAlertRuleRequestTriggerConditionExtension Extension { get; set; }
            public class UpdateAlertRuleRequestTriggerConditionExtension : TeaModel {
                /// <summary>
                /// <para>The settings for alerts when a cycle has not finished.</para>
                /// </summary>
                [NameInMap("CycleUnfinished")]
                [Validation(Required=false)]
                public UpdateAlertRuleRequestTriggerConditionExtensionCycleUnfinished CycleUnfinished { get; set; }
                public class UpdateAlertRuleRequestTriggerConditionExtensionCycleUnfinished : TeaModel {
                    /// <summary>
                    /// <para>The list of cycle and time configurations.</para>
                    /// </summary>
                    [NameInMap("CycleAndTime")]
                    [Validation(Required=false)]
                    public List<UpdateAlertRuleRequestTriggerConditionExtensionCycleUnfinishedCycleAndTime> CycleAndTime { get; set; }
                    public class UpdateAlertRuleRequestTriggerConditionExtensionCycleUnfinishedCycleAndTime : TeaModel {
                        /// <summary>
                        /// <para>The cycle ID. Valid values: 1 to 288.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("CycleId")]
                        [Validation(Required=false)]
                        public int? CycleId { get; set; }

                        /// <summary>
                        /// <para>The deadline for completion, in <c>hh:mm</c> format. Valid values for <c>hh</c>: 0 to 47. Valid values for <c>mm</c>: 0 to 59.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>01:00</para>
                        /// </summary>
                        [NameInMap("Time")]
                        [Validation(Required=false)]
                        public string Time { get; set; }

                    }

                }

                /// <summary>
                /// <para>The alert configuration for error alerting.</para>
                /// </summary>
                [NameInMap("Error")]
                [Validation(Required=false)]
                public UpdateAlertRuleRequestTriggerConditionExtensionError Error { get; set; }
                public class UpdateAlertRuleRequestTriggerConditionExtensionError : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to generate an alert when an offline task is automatically rerun due to a failure.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AutoRerunAlertEnabled")]
                    [Validation(Required=false)]
                    public bool? AutoRerunAlertEnabled { get; set; }

                    /// <summary>
                    /// <para>The IDs of the real-time computing tasks to monitor.</para>
                    /// </summary>
                    [NameInMap("StreamTaskIds")]
                    [Validation(Required=false)]
                    public List<long?> StreamTaskIds { get; set; }

                }

                /// <summary>
                /// <para>The alert configuration for node instance error count alerting.</para>
                /// </summary>
                [NameInMap("InstanceErrorCount")]
                [Validation(Required=false)]
                public UpdateAlertRuleRequestTriggerConditionExtensionInstanceErrorCount InstanceErrorCount { get; set; }
                public class UpdateAlertRuleRequestTriggerConditionExtensionInstanceErrorCount : TeaModel {
                    /// <summary>
                    /// <para>The number of task instances with errors. Valid values: 1 to 10000.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("Count")]
                    [Validation(Required=false)]
                    public int? Count { get; set; }

                }

                /// <summary>
                /// <para>The alert configuration for node instance error percentage alerting.</para>
                /// </summary>
                [NameInMap("InstanceErrorPercentage")]
                [Validation(Required=false)]
                public UpdateAlertRuleRequestTriggerConditionExtensionInstanceErrorPercentage InstanceErrorPercentage { get; set; }
                public class UpdateAlertRuleRequestTriggerConditionExtensionInstanceErrorPercentage : TeaModel {
                    /// <summary>
                    /// <para>The percentage of instances with errors. Valid values: 1 to 100.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("Percentage")]
                    [Validation(Required=false)]
                    public int? Percentage { get; set; }

                }

                /// <summary>
                /// <para>The alert configuration for transferred instance fluctuation alerting.</para>
                /// </summary>
                [NameInMap("InstanceTransferFluctuate")]
                [Validation(Required=false)]
                public UpdateAlertRuleRequestTriggerConditionExtensionInstanceTransferFluctuate InstanceTransferFluctuate { get; set; }
                public class UpdateAlertRuleRequestTriggerConditionExtensionInstanceTransferFluctuate : TeaModel {
                    /// <summary>
                    /// <para>The percentage of fluctuation in the number of transferred instances. Valid values: 1 to 100.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("Percentage")]
                    [Validation(Required=false)]
                    public int? Percentage { get; set; }

                    /// <summary>
                    /// <para>The type of fluctuation in the number of transferred instances. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>abs: Absolute value.</description></item>
                    /// <item><description>increase: Increase.</description></item>
                    /// <item><description>decrease: Decrease.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>abs</para>
                    /// </summary>
                    [NameInMap("Trend")]
                    [Validation(Required=false)]
                    public string Trend { get; set; }

                }

                /// <summary>
                /// <para>The alert configuration for timeout alerting.</para>
                /// </summary>
                [NameInMap("Timeout")]
                [Validation(Required=false)]
                public UpdateAlertRuleRequestTriggerConditionExtensionTimeout Timeout { get; set; }
                public class UpdateAlertRuleRequestTriggerConditionExtensionTimeout : TeaModel {
                    /// <summary>
                    /// <para>The timeout period. Unit: minutes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("TimeoutInMinutes")]
                    [Validation(Required=false)]
                    public int? TimeoutInMinutes { get; set; }

                }

                /// <summary>
                /// <para>The settings for alerts when an instance has not finished.</para>
                /// </summary>
                [NameInMap("UnFinished")]
                [Validation(Required=false)]
                public UpdateAlertRuleRequestTriggerConditionExtensionUnFinished UnFinished { get; set; }
                public class UpdateAlertRuleRequestTriggerConditionExtensionUnFinished : TeaModel {
                    /// <summary>
                    /// <para>The deadline for completion, in <c>hh:mm</c> format. Valid values for <c>hh</c>: 0 to 47. Valid values for <c>mm</c>: 0 to 59.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>12:00</para>
                    /// </summary>
                    [NameInMap("UnFinishedTime")]
                    [Validation(Required=false)]
                    public string UnFinishedTime { get; set; }

                }

            }

            /// <summary>
            /// <para>The monitored object.</para>
            /// </summary>
            [NameInMap("Target")]
            [Validation(Required=false)]
            public UpdateAlertRuleRequestTriggerConditionTarget Target { get; set; }
            public class UpdateAlertRuleRequestTriggerConditionTarget : TeaModel {
                /// <summary>
                /// <para>The whitelist of monitored tasks.</para>
                /// </summary>
                [NameInMap("AllowTasks")]
                [Validation(Required=false)]
                public List<long?> AllowTasks { get; set; }

                /// <summary>
                /// <para>The list of monitored object IDs.</para>
                /// </summary>
                [NameInMap("Ids")]
                [Validation(Required=false)]
                public List<long?> Ids { get; set; }

                /// <summary>
                /// <para>The monitored object type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Task: Node.</description></item>
                /// <item><description>Baseline: Baseline.</description></item>
                /// <item><description>Project: Workspace.</description></item>
                /// <item><description>BizProcess: Business flow.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Task</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The type of the trigger condition. The value is case-sensitive. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Finished: The instance is completed.</description></item>
            /// <item><description>UnFinished: The instance is not completed.</description></item>
            /// <item><description>Error: An error occurs on the instance.</description></item>
            /// <item><description>CycleUnfinished: The instance cycle is not completed.</description></item>
            /// <item><description>Timeout: The instance times out.</description></item>
            /// <item><description>InstanceTransferComplete: The task is transferred to an instance.</description></item>
            /// <item><description>InstanceTransferFluctuate: The number of instances fluctuates.</description></item>
            /// <item><description>ExhaustedError: An error still occurs after automatic reruns.</description></item>
            /// <item><description>InstanceKeyword: The error instance contains a keyword.</description></item>
            /// <item><description>InstanceErrorCount: The number of error instances.</description></item>
            /// <item><description>InstanceErrorPercentage: The percentage of error instances.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Error</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

    }

}
