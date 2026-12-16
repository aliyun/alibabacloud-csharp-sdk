// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetDataQualityAlertRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The data quality alert rule.</para>
        /// </summary>
        [NameInMap("DataQualityAlertRule")]
        [Validation(Required=false)]
        public GetDataQualityAlertRuleResponseBodyDataQualityAlertRule DataQualityAlertRule { get; set; }
        public class GetDataQualityAlertRuleResponseBodyDataQualityAlertRule : TeaModel {
            /// <summary>
            /// <para>The alert condition of the data quality alert rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>results.any { r -&gt; r.status == &quot;fail&quot; &amp;&amp; r.rule.severity == &quot;High&quot; }</para>
            /// </summary>
            [NameInMap("Condition")]
            [Validation(Required=false)]
            public string Condition { get; set; }

            /// <summary>
            /// <para>The ID of the data quality alert rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>21045</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The alert notification configuration.</para>
            /// </summary>
            [NameInMap("Notification")]
            [Validation(Required=false)]
            public GetDataQualityAlertRuleResponseBodyDataQualityAlertRuleNotification Notification { get; set; }
            public class GetDataQualityAlertRuleResponseBodyDataQualityAlertRuleNotification : TeaModel {
                /// <summary>
                /// <para>The notification channels. You can combine email and SMS. Otherwise, specify only one channel.</para>
                /// </summary>
                [NameInMap("Channels")]
                [Validation(Required=false)]
                public List<string> Channels { get; set; }

                /// <summary>
                /// <para>The list of recipients for this alert rule. The list contains one recipient.</para>
                /// </summary>
                [NameInMap("Receivers")]
                [Validation(Required=false)]
                public List<GetDataQualityAlertRuleResponseBodyDataQualityAlertRuleNotificationReceivers> Receivers { get; set; }
                public class GetDataQualityAlertRuleResponseBodyDataQualityAlertRuleNotificationReceivers : TeaModel {
                    /// <summary>
                    /// <para>The additional configuration required for the alert recipient. When ReceiverType is set to DingdingUrl, you can set this parameter to <c>{&quot;atAll&quot;:true}</c> to mention all members.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;atAll&quot;:true}</para>
                    /// </summary>
                    [NameInMap("Extension")]
                    [Validation(Required=false)]
                    public string Extension { get; set; }

                    /// <summary>
                    /// <para>The type of the alert recipient. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>ShiftSchedule</description></item>
                    /// <item><description>WebhookUrl</description></item>
                    /// <item><description>FeishuUrl</description></item>
                    /// <item><description>TaskOwner</description></item>
                    /// <item><description>WeixinUrl</description></item>
                    /// <item><description>DingdingUrl</description></item>
                    /// <item><description>DataQualityScanOwner</description></item>
                    /// <item><description>AliUid</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TaskOwner</para>
                    /// </summary>
                    [NameInMap("ReceiverType")]
                    [Validation(Required=false)]
                    public string ReceiverType { get; set; }

                    /// <summary>
                    /// <para>The value of the alert recipient.</para>
                    /// </summary>
                    [NameInMap("ReceiverValues")]
                    [Validation(Required=false)]
                    public List<string> ReceiverValues { get; set; }

                }

            }

            /// <summary>
            /// <para>The ID of the DataWorks workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>90912</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

            /// <summary>
            /// <para>The target of the data quality alert rule.</para>
            /// </summary>
            [NameInMap("Target")]
            [Validation(Required=false)]
            public GetDataQualityAlertRuleResponseBodyDataQualityAlertRuleTarget Target { get; set; }
            public class GetDataQualityAlertRuleResponseBodyDataQualityAlertRuleTarget : TeaModel {
                /// <summary>
                /// <para>The list of data quality monitoring IDs associated with this alert rule. The list contains one ID.</para>
                /// </summary>
                [NameInMap("Ids")]
                [Validation(Required=false)]
                public List<long?> Ids { get; set; }

                /// <summary>
                /// <para>The type of the monitored object. Only <c>DataQualityScan</c> is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DataQualityScan</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0bc14115****159376359</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
