// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryMobilesCardSupportRequest : TeaModel {
        /// <summary>
        /// <para>The encryption method for phone numbers. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SHA1: SHA1 encryption.</description></item>
        /// <item><description>NORMAL: No encryption. Phone numbers are transmitted in plaintext.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NORMAL</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("EncryptType")]
        [Validation(Required=false)]
        public string EncryptType { get; set; }

        /// <summary>
        /// <para>The list of phone numbers.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Mobiles")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Mobiles { get; set; }

        /// <summary>
        /// <para>The code of the card SMS template. You can view the code on the China Mainland Message &gt; <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page in the console.</para>
        /// <remarks>
        /// <para>The template must be a card SMS template that has been added and approved.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CARD_SMS_2****</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

    }

}
