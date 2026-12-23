// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class UpdateCloudGtmGlobalAlertRequest : TeaModel {
        /// <summary>
        /// <para>The language in which the response is returned. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>zh-CN: Chinese.</para>
        /// </description></item>
        /// <item><description><para>en-US: English.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>en-US</para>
        /// </summary>
        [NameInMap("AcceptLanguage")]
        [Validation(Required=false)]
        public string AcceptLanguage { get; set; }

        /// <summary>
        /// <para>The list of alert configurations.</para>
        /// </summary>
        [NameInMap("AlertConfig")]
        [Validation(Required=false)]
        public List<UpdateCloudGtmGlobalAlertRequestAlertConfig> AlertConfig { get; set; }
        public class UpdateCloudGtmGlobalAlertRequestAlertConfig : TeaModel {
            /// <summary>
            /// <para>Specifies whether to configure DingTalk alert notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Configured. A DingTalk notification is sent when an alert is triggered.</description></item>
            /// <item><description>false: Not configured.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("DingtalkNotice")]
            [Validation(Required=false)]
            public bool? DingtalkNotice { get; set; }

            /// <summary>
            /// <para>Specifies whether to configure email alert notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>true: Configured. An email notification is sent when an alert is triggered.</para>
            /// </description></item>
            /// <item><description><para>false or null: Not configured.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EmailNotice")]
            [Validation(Required=false)]
            public bool? EmailNotice { get; set; }

            /// <summary>
            /// <para>The alert event type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>addr_alert: The address is unavailable.</para>
            /// </description></item>
            /// <item><description><para>addr_resume: The address is available.</para>
            /// </description></item>
            /// <item><description><para>addr_pool_unavailable: The address pool is unavailable.</para>
            /// </description></item>
            /// <item><description><para>addr_pool_available: The address pool is available.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>addr_alert</para>
            /// </summary>
            [NameInMap("NoticeType")]
            [Validation(Required=false)]
            public string NoticeType { get; set; }

            /// <summary>
            /// <para>The queries per second (QPS) threshold.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("QpsThreshold")]
            [Validation(Required=false)]
            public long? QpsThreshold { get; set; }

            /// <summary>
            /// <para>Specifies whether to configure SMS alert notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Configured. An SMS notification is sent when an alert is triggered.</description></item>
            /// <item><description>false or null: Not configured.</description></item>
            /// </list>
            /// <para>SMS notifications are supported only on the Alibaba Cloud China site and are not supported on the Alibaba Cloud International site.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SmsNotice")]
            [Validation(Required=false)]
            public bool? SmsNotice { get; set; }

            /// <summary>
            /// <para>The threshold. This parameter is supported only for spike and drop metrics.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Threshold")]
            [Validation(Required=false)]
            public int? Threshold { get; set; }

        }

        /// <summary>
        /// <para>The list of alert notification groups.</para>
        /// </summary>
        [NameInMap("AlertGroup")]
        [Validation(Required=false)]
        public List<string> AlertGroup { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can customize the value of this parameter, but you must ensure that it is unique among different requests. The value can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1ae05db4-10e7-11ef-b126-00163e24**22</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
