// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class SendRCSRequest : TeaModel {
        /// <summary>
        /// <para>The external transaction extension field, which is carried in the receipt message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12391244932857</para>
        /// </summary>
        [NameInMap("OutId")]
        [Validation(Required=false)]
        public string OutId { get; set; }

        /// <summary>
        /// <para>The 11-digit mobile phone number.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13500001234</para>
        /// </summary>
        [NameInMap("PhoneNumbers")]
        [Validation(Required=false)]
        public string PhoneNumbers { get; set; }

        /// <summary>
        /// <para>The SMS signature name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud 5G Message</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The template code.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RCS_SMS_10001052</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

        /// <summary>
        /// <para>The template parameters in JSON format. Example: {&quot;username&quot;:&quot;Xiao Li&quot;,&quot;account&quot;:&quot;1001112&quot;}.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;username&quot;:&quot;Xiao Li&quot;,&quot;account&quot;:&quot;1001112&quot;}</para>
        /// </summary>
        [NameInMap("TemplateParam")]
        [Validation(Required=false)]
        public string TemplateParam { get; set; }

    }

}
