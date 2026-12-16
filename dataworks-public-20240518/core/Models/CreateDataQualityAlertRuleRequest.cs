// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateDataQualityAlertRuleRequest : TeaModel {
        /// <summary>
        /// <para>The alert condition for the data quality monitoring alert rule.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>results.any { r -&gt; r.status == &quot;fail&quot; &amp;&amp; r.rule.severity == &quot;High&quot; }</para>
        /// </summary>
        [NameInMap("Condition")]
        [Validation(Required=false)]
        public string Condition { get; set; }

        /// <summary>
        /// <para>The list of alert channels.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Notification")]
        [Validation(Required=false)]
        public CreateDataQualityAlertRuleRequestNotification Notification { get; set; }
        public class CreateDataQualityAlertRuleRequestNotification : TeaModel {
            /// <summary>
            /// <para>The notification channels. You can combine email and SMS. Otherwise, specify only one channel.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Channels")]
            [Validation(Required=false)]
            public List<string> Channels { get; set; }

            /// <summary>
            /// <para>The list of alert recipients. Specify exactly one recipient.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Receivers")]
            [Validation(Required=false)]
            public List<CreateDataQualityAlertRuleRequestNotificationReceivers> Receivers { get; set; }
            public class CreateDataQualityAlertRuleRequestNotificationReceivers : TeaModel {
                /// <summary>
                /// <para>The additional configuration for the alert recipient. When <c>ReceiverType</c> is <c>DingdingUrl</c>, you can set this parameter to <c>{&quot;atAll&quot;:true}</c> to mention all members.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;atAll&quot;:true}</para>
                /// </summary>
                [NameInMap("Extension")]
                [Validation(Required=false)]
                public string Extension { get; set; }

                /// <summary>
                /// <para>The type of the alert recipient.</para>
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
        /// <para>The project ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The monitoring target for the data quality alert rule.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Target")]
        [Validation(Required=false)]
        public CreateDataQualityAlertRuleRequestTarget Target { get; set; }
        public class CreateDataQualityAlertRuleRequestTarget : TeaModel {
            /// <summary>
            /// <para>The ID of the data quality scan to be monitored. Specify exactly one ID. You can use the <c>PageInfo.DataQualityScans[].Id</c> value returned by <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataQualityScans">ListDataQualityScans</a>.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Ids")]
            [Validation(Required=false)]
            public List<long?> Ids { get; set; }

            /// <summary>
            /// <para>The type of the monitored object. Only DataQualityScan is supported.</para>
            /// <para>This parameter is required.</para>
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
