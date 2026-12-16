// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateDataQualityAlertRuleRequest : TeaModel {
        /// <summary>
        /// <para>The alert condition of the data quality monitoring alert rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>results.any { r -&gt; r.status == &quot;fail&quot; &amp;&amp; r.rule.severity == &quot;High&quot; }</para>
        /// </summary>
        [NameInMap("Condition")]
        [Validation(Required=false)]
        public string Condition { get; set; }

        /// <summary>
        /// <para>The ID of the data quality monitoring alert rule. You can obtain the ID from the <c>PageInfo.DataQualityAlertRules[].Id</c> parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataQualityAlertRules">ListDataQualityAlertRules</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>105412</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The alert notification configuration.</para>
        /// </summary>
        [NameInMap("Notification")]
        [Validation(Required=false)]
        public UpdateDataQualityAlertRuleRequestNotification Notification { get; set; }
        public class UpdateDataQualityAlertRuleRequestNotification : TeaModel {
            /// <summary>
            /// <para>The notification channels. You can combine email and SMS. Otherwise, specify only one channel.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Channels")]
            [Validation(Required=false)]
            public List<string> Channels { get; set; }

            /// <summary>
            /// <para>The list of alert recipients. Specify only one recipient.</para>
            /// </summary>
            [NameInMap("Receivers")]
            [Validation(Required=false)]
            public List<UpdateDataQualityAlertRuleRequestNotificationReceivers> Receivers { get; set; }
            public class UpdateDataQualityAlertRuleRequestNotificationReceivers : TeaModel {
                /// <summary>
                /// <para>The additional configuration for the alert recipient. When <c>ReceiverType</c> is <c>DingdingUrl</c>, you can set <c>{&quot;atAll&quot;:true}</c> to mention everyone.</para>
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
                /// <item><description>AliUid</description></item>
                /// <item><description>WebhookUrl</description></item>
                /// <item><description>DingdingUrl</description></item>
                /// <item><description>WeixinUrl</description></item>
                /// <item><description>FeishuUrl</description></item>
                /// <item><description>TaskOwner</description></item>
                /// <item><description>DataQualityScanOwner</description></item>
                /// <item><description>ShiftSchedule</description></item>
                /// </list>
                /// <para>This parameter is required.</para>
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
        /// <para>1000</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The target of the data quality monitoring alert rule.</para>
        /// </summary>
        [NameInMap("Target")]
        [Validation(Required=false)]
        public UpdateDataQualityAlertRuleRequestTarget Target { get; set; }
        public class UpdateDataQualityAlertRuleRequestTarget : TeaModel {
            /// <summary>
            /// <para>The ID of the data quality scan currently associated with the rule. Specify only one ID. The ID must be the same as the <c>DataQualityAlertRule.Target.Ids</c> parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/GetDataQualityAlertRule">GetDataQualityAlertRule</a> operation.</para>
            /// </summary>
            [NameInMap("Ids")]
            [Validation(Required=false)]
            public List<long?> Ids { get; set; }

            /// <summary>
            /// <para>The type of the monitored object. Only DataQualityScan is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DataQualityScan</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

    }

}
