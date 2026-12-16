// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetAlertRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the custom rule.</para>
        /// </summary>
        [NameInMap("AlertRule")]
        [Validation(Required=false)]
        public GetAlertRuleResponseBodyAlertRule AlertRule { get; set; }
        public class GetAlertRuleResponseBodyAlertRule : TeaModel {
            /// <summary>
            /// <para>Indicates whether the alert rule is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The ID of the custom rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16035</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The name of the custom rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>error_rule</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The alert notification configuration.</para>
            /// </summary>
            [NameInMap("Notification")]
            [Validation(Required=false)]
            public GetAlertRuleResponseBodyAlertRuleNotification Notification { get; set; }
            public class GetAlertRuleResponseBodyAlertRuleNotification : TeaModel {
                /// <summary>
                /// <para>The list of alert channels.</para>
                /// </summary>
                [NameInMap("Channels")]
                [Validation(Required=false)]
                public List<string> Channels { get; set; }

                /// <summary>
                /// <para>The alert interval, in minutes. Valid values: 5 to 10000.</para>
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
                public List<GetAlertRuleResponseBodyAlertRuleNotificationReceivers> Receivers { get; set; }
                public class GetAlertRuleResponseBodyAlertRuleNotificationReceivers : TeaModel {
                    /// <summary>
                    /// <para>The additional configuration required for the alert recipient. If ReceiverType is set to DingdingUrl, you can set this parameter to {&quot;atAll&quot;:true} to mention all members.</para>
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
                    /// <item><description>AliUid: Alibaba Cloud UID</description></item>
                    /// <item><description>ShiftSchedule: shift schedule</description></item>
                    /// <item><description>TaskOwner: node owner, applicable to custom alerting and event alerting</description></item>
                    /// <item><description>Owner: owner, applicable to baseline alerting</description></item>
                    /// <item><description>WebhookUrl: custom webhook URL</description></item>
                    /// <item><description>DingdingUrl: DingTalk webhook URL</description></item>
                    /// <item><description>FeishuUrl: Lark webhook URL</description></item>
                    /// <item><description>WeixinUrl: WeCom webhook URL</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>WebhookUrl</para>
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
                /// <para>The end time of the alert silence period, in the 24-hour format <c>HH:mm</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>23:00</para>
                /// </summary>
                [NameInMap("SilenceEndTime")]
                [Validation(Required=false)]
                public string SilenceEndTime { get; set; }

                /// <summary>
                /// <para>The start time of the alert silence period, in the 24-hour format <c>HH:mm</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>22:00</para>
                /// </summary>
                [NameInMap("SilenceStartTime")]
                [Validation(Required=false)]
                public string SilenceStartTime { get; set; }

            }

            /// <summary>
            /// <para>The Alibaba Cloud UID of the owner of the custom rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>279961421580845157</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The conditions that trigger the alert.</para>
            /// </summary>
            [NameInMap("TriggerCondition")]
            [Validation(Required=false)]
            public GetAlertRuleResponseBodyAlertRuleTriggerCondition TriggerCondition { get; set; }
            public class GetAlertRuleResponseBodyAlertRuleTriggerCondition : TeaModel {
                /// <summary>
                /// <para>The extension information. This parameter is required for some trigger conditions.</para>
                /// </summary>
                [NameInMap("Extension")]
                [Validation(Required=false)]
                public GetAlertRuleResponseBodyAlertRuleTriggerConditionExtension Extension { get; set; }
                public class GetAlertRuleResponseBodyAlertRuleTriggerConditionExtension : TeaModel {
                    /// <summary>
                    /// <para>The settings for alerts when a cycle has not finished.</para>
                    /// </summary>
                    [NameInMap("CycleUnfinished")]
                    [Validation(Required=false)]
                    public GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionCycleUnfinished CycleUnfinished { get; set; }
                    public class GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionCycleUnfinished : TeaModel {
                        /// <summary>
                        /// <para>The list of cycle and time configurations.</para>
                        /// </summary>
                        [NameInMap("CycleAndTime")]
                        [Validation(Required=false)]
                        public List<GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionCycleUnfinishedCycleAndTime> CycleAndTime { get; set; }
                        public class GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionCycleUnfinishedCycleAndTime : TeaModel {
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
                            /// <para>12:00</para>
                            /// </summary>
                            [NameInMap("Time")]
                            [Validation(Required=false)]
                            public string Time { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>The error alert configuration.</para>
                    /// </summary>
                    [NameInMap("Error")]
                    [Validation(Required=false)]
                    public GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionError Error { get; set; }
                    public class GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionError : TeaModel {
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
                    /// <para>The instance error count alert configuration.</para>
                    /// </summary>
                    [NameInMap("InstanceErrorCount")]
                    [Validation(Required=false)]
                    public GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionInstanceErrorCount InstanceErrorCount { get; set; }
                    public class GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionInstanceErrorCount : TeaModel {
                        /// <summary>
                        /// <para>The number of error instances. Valid values: 1 to 10000.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Count")]
                        [Validation(Required=false)]
                        public int? Count { get; set; }

                    }

                    /// <summary>
                    /// <para>The instance error percentage alert configuration.</para>
                    /// </summary>
                    [NameInMap("InstanceErrorPercentage")]
                    [Validation(Required=false)]
                    public GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionInstanceErrorPercentage InstanceErrorPercentage { get; set; }
                    public class GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionInstanceErrorPercentage : TeaModel {
                        /// <summary>
                        /// <para>The percentage of error instances. Valid values: 1 to 100.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Percentage")]
                        [Validation(Required=false)]
                        public int? Percentage { get; set; }

                    }

                    /// <summary>
                    /// <para>The task-to-instance transfer fluctuation alert configuration.</para>
                    /// </summary>
                    [NameInMap("InstanceTransferFluctuate")]
                    [Validation(Required=false)]
                    public GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionInstanceTransferFluctuate InstanceTransferFluctuate { get; set; }
                    public class GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionInstanceTransferFluctuate : TeaModel {
                        /// <summary>
                        /// <para>The fluctuation percentage of the task-to-instance transfer. Valid values: 1 to 100.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Percentage")]
                        [Validation(Required=false)]
                        public int? Percentage { get; set; }

                        /// <summary>
                        /// <para>The fluctuation type of the task-to-instance transfer. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>abs: absolute value</description></item>
                        /// <item><description>increase: increase</description></item>
                        /// <item><description>decrease: decrease</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Trend")]
                        [Validation(Required=false)]
                        public string Trend { get; set; }

                    }

                    /// <summary>
                    /// <para>The timeout alert configuration.</para>
                    /// </summary>
                    [NameInMap("Timeout")]
                    [Validation(Required=false)]
                    public GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionTimeout Timeout { get; set; }
                    public class GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionTimeout : TeaModel {
                        /// <summary>
                        /// <para>The timeout period, in minutes.</para>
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
                    public GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionUnFinished UnFinished { get; set; }
                    public class GetAlertRuleResponseBodyAlertRuleTriggerConditionExtensionUnFinished : TeaModel {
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
                public GetAlertRuleResponseBodyAlertRuleTriggerConditionTarget Target { get; set; }
                public class GetAlertRuleResponseBodyAlertRuleTriggerConditionTarget : TeaModel {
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
                    /// <item><description>Task: node</description></item>
                    /// <item><description>Baseline: baseline</description></item>
                    /// <item><description>Project: workspace</description></item>
                    /// <item><description>BizProcess: business flow</description></item>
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
                /// <para>The type of the trigger condition. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Finished: the instance is completed</description></item>
                /// <item><description>UnFinished: the instance is not completed</description></item>
                /// <item><description>Error: an error occurs on the instance</description></item>
                /// <item><description>CycleUnfinished: the instance cycle is not completed</description></item>
                /// <item><description>Timeout: the instance times out</description></item>
                /// <item><description>InstanceTransferComplete: the task-to-instance transfer is completed</description></item>
                /// <item><description>InstanceTransferFluctuate: the number of instances fluctuates</description></item>
                /// <item><description>ExhaustedError: an error still occurs after automatic reruns</description></item>
                /// <item><description>InstanceKeyword: the error instance contains a keyword</description></item>
                /// <item><description>InstanceErrorCount: the number of error instances</description></item>
                /// <item><description>InstanceErrorPercentage: the proportion of error instances </description></item>
                /// <item><description>ResourceGroupPercentage: the resource group utilization rate</description></item>
                /// <item><description>ResourceGroupWaitCount: the number of instances waiting for resources in the resource group</description></item>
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

        /// <summary>
        /// <para>The ID of the request. You can use the ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8abcb91f-d266-4073-b907-2ed****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
