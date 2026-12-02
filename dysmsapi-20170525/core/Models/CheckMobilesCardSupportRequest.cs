// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class CheckMobilesCardSupportRequest : TeaModel {
        /// <summary>
        /// <para>The list of phone numbers to query.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Mobiles")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Mobiles { get; set; }

        /// <summary>
        /// <para>The code of the card message template.
        /// Log on to the China Short Message Service console and go to the <a href="https://dysms.console.aliyun.com/domestic/card">China Card Messages</a> page. On the <b>Template Management</b> tab, view the list of card message templates.</para>
        /// <remarks>
        /// <para>The template must be added and approved.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CARD_SMS_****</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

    }

}
