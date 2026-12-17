// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pvtz20180101.Models
{
    public class UpdatePvtzGlobalAlertRequest : TeaModel {
        /// <summary>
        /// <para>The supported language. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zh-CN: Chinese.</description></item>
        /// <item><description>en-US: English.</description></item>
        /// <item><description>ja: Japanese.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("AcceptLanguage")]
        [Validation(Required=false)]
        public string AcceptLanguage { get; set; }

        /// <summary>
        /// <para>The list of global alert notification configurations.</para>
        /// </summary>
        [NameInMap("AlertConfig")]
        [Validation(Required=false)]
        public List<UpdatePvtzGlobalAlertRequestAlertConfig> AlertConfig { get; set; }
        public class UpdatePvtzGlobalAlertRequestAlertConfig : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable DingTalk notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DingtalkNotice")]
            [Validation(Required=false)]
            public bool? DingtalkNotice { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable email notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("EmailNotice")]
            [Validation(Required=false)]
            public bool? EmailNotice { get; set; }

            /// <summary>
            /// <para>The alert event type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>resolve_success_decrease_ratio: A sudden drop in the DNS resolution success rate.</description></item>
            /// <item><description>resolve_qps_increase_ratio: A sudden increase in queries per second (QPS).</description></item>
            /// <item><description>resolve_qps_decrease_ratio: A sudden drop in QPS.</description></item>
            /// <item><description>resolve_rt_avg: The average DNS resolution latency exceeds the threshold.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>resolve_rt_avg</para>
            /// </summary>
            [NameInMap("NoticeType")]
            [Validation(Required=false)]
            public string NoticeType { get; set; }

            /// <summary>
            /// <para>The QPS threshold.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("QpsThreshold")]
            [Validation(Required=false)]
            public long? QpsThreshold { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable SMS notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.
            /// SMS notifications are disabled for users on the Alibaba Cloud International site.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SmsNotice")]
            [Validation(Required=false)]
            public bool? SmsNotice { get; set; }

            /// <summary>
            /// <para>The alert threshold. For a sudden drop in the DNS resolution success rate or a sudden increase or drop in QPS, enter a percentage value. For the average DNS resolution latency, enter a latency value in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>150</para>
            /// </summary>
            [NameInMap("Threshold")]
            [Validation(Required=false)]
            public int? Threshold { get; set; }

        }

        /// <summary>
        /// <para>The list of contact groups that receive alert notifications.</para>
        /// </summary>
        [NameInMap("AlertGroup")]
        [Validation(Required=false)]
        public List<string> AlertGroup { get; set; }

        /// <summary>
        /// <para>The client token used for backend request tracking.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7b96f4c93d52450b8a6a19c720de4831</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
