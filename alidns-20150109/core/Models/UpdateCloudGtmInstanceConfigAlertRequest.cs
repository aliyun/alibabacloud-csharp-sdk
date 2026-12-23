// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class UpdateCloudGtmInstanceConfigAlertRequest : TeaModel {
        /// <summary>
        /// <para>The language of the response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zh-CN: Chinese.</description></item>
        /// <item><description>en-US: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("AcceptLanguage")]
        [Validation(Required=false)]
        public string AcceptLanguage { get; set; }

        /// <summary>
        /// <para>The list of alert configurations.</para>
        /// </summary>
        [NameInMap("AlertConfig")]
        [Validation(Required=false)]
        public List<UpdateCloudGtmInstanceConfigAlertRequestAlertConfig> AlertConfig { get; set; }
        public class UpdateCloudGtmInstanceConfigAlertRequestAlertConfig : TeaModel {
            /// <summary>
            /// <para>Specifies whether to configure DingTalk alert notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>true: Configured. A DingTalk notification is sent when an alert event occurs.</para>
            /// </description></item>
            /// <item><description><para>false: Not configured.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DingtalkNotice")]
            [Validation(Required=false)]
            public bool? DingtalkNotice { get; set; }

            /// <summary>
            /// <para>Specifies whether to configure email alert notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>true: Configured. An email notification is sent when an alert event occurs.</para>
            /// </description></item>
            /// <item><description><para>false: Not configured.</para>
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
            /// <item><description><para>addr_resume: The address recovers to active.</para>
            /// </description></item>
            /// <item><description><para>addr_pool_unavailable: The IPAM pool is unavailable.</para>
            /// </description></item>
            /// <item><description><para>addr_pool_available: The IPAM pool recovers to active.</para>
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
            /// <para>Specifies whether to configure SMS alert notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>true: Configured. An SMS notification is sent when an alert event occurs.</para>
            /// </description></item>
            /// <item><description><para>false: Not configured.</para>
            /// </description></item>
            /// </list>
            /// <para>SMS notifications are supported only on the China site and are not supported on the International site.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SmsNotice")]
            [Validation(Required=false)]
            public bool? SmsNotice { get; set; }

        }

        /// <summary>
        /// <para>The list of alert notification groups.</para>
        /// </summary>
        [NameInMap("AlertGroup")]
        [Validation(Required=false)]
        public List<string> AlertGroup { get; set; }

        /// <summary>
        /// <para>The alert configuration mode of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>global: Inherits the instance alert configuration. The instance uses the instance alert configuration.</para>
        /// </description></item>
        /// <item><description><para>instance_config: Uses a custom alert configuration.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>global</para>
        /// </summary>
        [NameInMap("AlertMode")]
        [Validation(Required=false)]
        public string AlertMode { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the token. Make sure that the token is unique among different requests. The token can contain a maximum of 64 ASCII characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1ae05db4-10e7-11ef-b126-00163e24**22</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The ID of the domain name instance configuration. You can configure both A and AAAA records for the same access domain name and GTM instance. In this case, two domain name instance configurations are generated for the GTM instance. The ConfigId uniquely identifies a domain name instance configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Config-000**11</para>
        /// </summary>
        [NameInMap("ConfigId")]
        [Validation(Required=false)]
        public string ConfigId { get; set; }

        /// <summary>
        /// <para>The ID of the Global Traffic Manager (GTM) 3.0 instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gtm-cn-zz11t58**0s</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

    }

}
