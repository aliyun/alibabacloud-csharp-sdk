// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListAlertRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PagingInfo")]
        [Validation(Required=false)]
        public ListAlertRulesResponseBodyPagingInfo PagingInfo { get; set; }
        public class ListAlertRulesResponseBodyPagingInfo : TeaModel {
            /// <summary>
            /// <para>The list of alert rules that meet the query conditions. You can pass the <c>Id</c> of a list item to the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/GetAlertRule">GetAlertRule</a> operation to query details such as the notification configuration.</para>
            /// </summary>
            [NameInMap("AlertRules")]
            [Validation(Required=false)]
            public List<ListAlertRulesResponseBodyPagingInfoAlertRules> AlertRules { get; set; }
            public class ListAlertRulesResponseBodyPagingInfoAlertRules : TeaModel {
                /// <summary>
                /// <para>Specifies whether the alert rule is enabled.</para>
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
                /// <para>22125</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The name of the custom rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>error_test</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The Alibaba Cloud UID of the owner of the custom rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1933790683****</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The condition that triggers the alert.</para>
                /// </summary>
                [NameInMap("TriggerCondition")]
                [Validation(Required=false)]
                public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerCondition TriggerCondition { get; set; }
                public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerCondition : TeaModel {
                    /// <summary>
                    /// <para>The extension information. Some trigger conditions require configuration.</para>
                    /// </summary>
                    [NameInMap("Extension")]
                    [Validation(Required=false)]
                    public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtension Extension { get; set; }
                    public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtension : TeaModel {
                        /// <summary>
                        /// <para>The alert configuration for unfinished cycles.</para>
                        /// </summary>
                        [NameInMap("CycleUnfinished")]
                        [Validation(Required=false)]
                        public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionCycleUnfinished CycleUnfinished { get; set; }
                        public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionCycleUnfinished : TeaModel {
                            /// <summary>
                            /// <para>The list of cycle and time configurations.</para>
                            /// </summary>
                            [NameInMap("CycleAndTime")]
                            [Validation(Required=false)]
                            public List<ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionCycleUnfinishedCycleAndTime> CycleAndTime { get; set; }
                            public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionCycleUnfinishedCycleAndTime : TeaModel {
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
                                /// <para>The time for triggering an unfinished-cycle alert, in hh:mm format. Valid values for hh: 0 to 47. Valid values for mm: 0 to 59.</para>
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
                        /// <para>The error alert configuration.</para>
                        /// </summary>
                        [NameInMap("Error")]
                        [Validation(Required=false)]
                        public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionError Error { get; set; }
                        public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionError : TeaModel {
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
                            /// <para>The IDs of the real-time computing tasks to be monitored.</para>
                            /// </summary>
                            [NameInMap("StreamTaskIds")]
                            [Validation(Required=false)]
                            public List<long?> StreamTaskIds { get; set; }

                        }

                        /// <summary>
                        /// <para>The alert configuration for the number of failed task instances.</para>
                        /// </summary>
                        [NameInMap("InstanceErrorCount")]
                        [Validation(Required=false)]
                        public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionInstanceErrorCount InstanceErrorCount { get; set; }
                        public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionInstanceErrorCount : TeaModel {
                            /// <summary>
                            /// <para>The number of failed task instances. Valid values: 1 to 10000.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>10</para>
                            /// </summary>
                            [NameInMap("Count")]
                            [Validation(Required=false)]
                            public int? Count { get; set; }

                        }

                        /// <summary>
                        /// <para>The alert configuration for the percentage of failed task instances.</para>
                        /// </summary>
                        [NameInMap("InstanceErrorPercentage")]
                        [Validation(Required=false)]
                        public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionInstanceErrorPercentage InstanceErrorPercentage { get; set; }
                        public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionInstanceErrorPercentage : TeaModel {
                            /// <summary>
                            /// <para>The percentage of failed instances. Valid values: 1 to 100.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>10</para>
                            /// </summary>
                            [NameInMap("Percentage")]
                            [Validation(Required=false)]
                            public int? Percentage { get; set; }

                        }

                        /// <summary>
                        /// <para>The task-to-instance transfer count fluctuation alert configuration.</para>
                        /// </summary>
                        [NameInMap("InstanceTransferFluctuate")]
                        [Validation(Required=false)]
                        public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionInstanceTransferFluctuate InstanceTransferFluctuate { get; set; }
                        public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionInstanceTransferFluctuate : TeaModel {
                            /// <summary>
                            /// <para>The percentage of the task-to-instance transfer count fluctuation. Valid values: 1 to 100.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>10</para>
                            /// </summary>
                            [NameInMap("Percentage")]
                            [Validation(Required=false)]
                            public int? Percentage { get; set; }

                            /// <summary>
                            /// <para>The type of the task-to-instance transfer count fluctuation. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>abs: absolute value</description></item>
                            /// <item><description>increase: increase</description></item>
                            /// <item><description>decrease: decrease</description></item>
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
                        /// <para>The timeout alert configuration.</para>
                        /// </summary>
                        [NameInMap("Timeout")]
                        [Validation(Required=false)]
                        public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionTimeout Timeout { get; set; }
                        public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionTimeout : TeaModel {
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
                        /// <para>The alert configuration for unfinished instances.</para>
                        /// </summary>
                        [NameInMap("UnFinished")]
                        [Validation(Required=false)]
                        public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionUnFinished UnFinished { get; set; }
                        public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionExtensionUnFinished : TeaModel {
                            /// <summary>
                            /// <para>The time for triggering an unfinished-instance alert, in hh:mm format. Valid values for hh: 0 to 47. Valid values for mm: 0 to 59.</para>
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
                    public ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionTarget Target { get; set; }
                    public class ListAlertRulesResponseBodyPagingInfoAlertRulesTriggerConditionTarget : TeaModel {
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
                        /// <item><description>BizProcess: business process</description></item>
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
                    /// <para>The alert trigger type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Finished: instance completed</description></item>
                    /// <item><description>UnFinished: instance not completed</description></item>
                    /// <item><description>Error: instance failed</description></item>
                    /// <item><description>CycleUnfinished: instance cycle not completed</description></item>
                    /// <item><description>Timeout: instance timeout</description></item>
                    /// <item><description>InstanceTransferComplete: task-to-instance transfer completed</description></item>
                    /// <item><description>InstanceTransferFluctuate: instance count fluctuation</description></item>
                    /// <item><description>ExhaustedError: error persists after automatic reruns</description></item>
                    /// <item><description>InstanceKeyword: failed instance contains a keyword</description></item>
                    /// <item><description>InstanceErrorCount: number of failed instances</description></item>
                    /// <item><description>InstanceErrorPercentage: percentage of failed instances</description></item>
                    /// <item><description>ResourceGroupPercentage: resource group utilization rate</description></item>
                    /// <item><description>ResourceGroupWaitCount: number of instances waiting for resources in the resource group</description></item>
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
            /// <para>The page number of the requested data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of alert rules that meet the query conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID. You can use this ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A6C6B486-E3A2-5D52-9E76-D938048****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
