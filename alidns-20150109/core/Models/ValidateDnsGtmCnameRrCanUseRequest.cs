// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class ValidateDnsGtmCnameRrCanUseRequest : TeaModel {
        /// <summary>
        /// <para>The CNAME access mode. Valid values: CUSTOM (custom), SYSTEM_ASSIGN (system-assigned).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CUSTOM</para>
        /// </summary>
        [NameInMap("CnameMode")]
        [Validation(Required=false)]
        public string CnameMode { get; set; }

        /// <summary>
        /// <para>The custom CNAME host record to be checked.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>www</para>
        /// </summary>
        [NameInMap("CnameRr")]
        [Validation(Required=false)]
        public string CnameRr { get; set; }

        /// <summary>
        /// <para>The CNAME access type. Valid values: PUBLIC (Internet-facing).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("CnameType")]
        [Validation(Required=false)]
        public string CnameType { get; set; }

        /// <summary>
        /// <para>The primary domain name used for CNAME access.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("CnameZone")]
        [Validation(Required=false)]
        public string CnameZone { get; set; }

        /// <summary>
        /// <para>The ID of the GTM instance whose hostname is to be checked.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gtm-cn-wwo3a3hbz**</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The language of the response. Valid values: zh for Chinese, en for English.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
