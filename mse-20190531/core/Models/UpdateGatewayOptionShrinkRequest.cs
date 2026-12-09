// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mse20190531.Models
{
    public class UpdateGatewayOptionShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The language of the response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>zh: Chinese.</para>
        /// </description></item>
        /// <item><description><para>en: English.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("AcceptLanguage")]
        [Validation(Required=false)]
        public string AcceptLanguage { get; set; }

        /// <summary>
        /// <para>The gateway ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>421</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public long? GatewayId { get; set; }

        /// <summary>
        /// <para>The details of the gateway options.</para>
        /// <list type="bullet">
        /// <item><description><para><b>TraceDetails</b>: the XTrace sampling description. Content: TraceEnabled specifies whether XTrace is enabled, and Sample specifies the sampling rate of XTrace.</para>
        /// </description></item>
        /// <item><description><para><b>LogConfigDetails</b>: the log delivery service description. Content: LogEnabled specifies whether log delivery to Simple Log Service (SLS) is enabled, ProjectName specifies the destination project for log delivery, and LogStoreName specifies the name of the Logstore.</para>
        /// </description></item>
        /// <item><description><para><b>EnableHardwareAcceleration</b>: specifies whether to enable hardware acceleration.</para>
        /// </description></item>
        /// <item><description><para><b>DisableHttp2Alpn</b>: specifies whether to disable the HTTP/2 protocol.</para>
        /// </description></item>
        /// <item><description><para><b>EnableWaf</b>: specifies whether to enable Web Application Firewall (WAF).</para>
        /// </description></item>
        /// </list>
        /// <para>Note: When this parameter is provided, it must include both the TraceDetails and LogConfigDetails sub-objects. Sub-fields such as TraceDetails.TraceEnable are required. If they are missing, InvalidParameter is returned.</para>
        /// </summary>
        [NameInMap("GatewayOption")]
        [Validation(Required=false)]
        public string GatewayOptionShrink { get; set; }

        /// <summary>
        /// <para>The unique ID of the gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-83b0ddb569434f82b9fe8e4c60c4****</para>
        /// </summary>
        [NameInMap("GatewayUniqueId")]
        [Validation(Required=false)]
        public string GatewayUniqueId { get; set; }

    }

}
