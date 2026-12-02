// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class GetCardSmsLinkRequest : TeaModel {
        /// <summary>
        /// <para>The encoding type of the short link for the card message. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: mass messaging</description></item>
        /// <item><description>2: personalized messaging</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("CardCodeType")]
        [Validation(Required=false)]
        public int? CardCodeType { get; set; }

        /// <summary>
        /// <para>The type of the short link for the card message. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: standard generated short code</description></item>
        /// <item><description>2: custom generated short code</description></item>
        /// </list>
        /// <remarks>
        /// <para>If <b>CardLinkType</b> is not specified, the default value is the standard generated short code. To generate a custom short code, contact Alibaba Cloud operations personnel for registration.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CardLinkType")]
        [Validation(Required=false)]
        public int? CardLinkType { get; set; }

        /// <summary>
        /// <para>The code of the card message template. Select an approved card message template code on the <a href="https://dysms.console.aliyun.com/domestic/card">Card Messages &gt; Template Management</a> page in the console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CARD_SMS_****</para>
        /// </summary>
        [NameInMap("CardTemplateCode")]
        [Validation(Required=false)]
        public string CardTemplateCode { get; set; }

        /// <summary>
        /// <para>The dynamic parameters of the card message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;customUrl&quot;:&quot;<a href="https://alibaba.com%22,%22dyncParams">https://alibaba.com&quot;,&quot;dyncParams</a>&quot;: &quot;{&quot;dynamicParamKey&quot;:&quot;dynamicParamValue&quot;}&quot;},{&quot;customUrl&quot;:&quot;<a href="https://alibaba.com%22,%22dyncParams">https://alibaba.com&quot;,&quot;dyncParams</a>&quot;: &quot;{&quot;dynamicParamKey&quot;:&quot;dynamicParamValue&quot;}&quot;}]</para>
        /// </summary>
        [NameInMap("CardTemplateParamJson")]
        [Validation(Required=false)]
        public string CardTemplateParamJson { get; set; }

        /// <summary>
        /// <para>The custom short code. The length must be 4 to 8 characters and can contain only digits and letters.</para>
        /// <remarks>
        /// <para>This parameter is required when the generation type is custom generated short code.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>abCde</para>
        /// </summary>
        [NameInMap("CustomShortCodeJson")]
        [Validation(Required=false)]
        public string CustomShortCodeJson { get; set; }

        /// <summary>
        /// <para>The short link domain name assigned to the sending account, which must be registered in advance.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>When <b>CardLinkType</b> is set to <b>2</b>, the <b>Domain</b> parameter is required.</description></item>
        /// <item><description>If the <b>Domain</b> parameter is not specified, the system default domain name is used. The length cannot exceed 100 characters.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>xxx.com</para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The extended field for the external ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BC20220608102511660860762****</para>
        /// </summary>
        [NameInMap("OutId")]
        [Validation(Required=false)]
        public string OutId { get; set; }

        /// <summary>
        /// <para>The mobile phone number, user ID, or internal system identifier.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>A maximum of 10,000 mobile phone numbers are supported.</description></item>
        /// <item><description>You can also use a custom identifier, which cannot exceed 60 characters in length.</description></item>
        /// <item><description>For OPPO templates, you can apply for a maximum of 10 at a time.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;1390000****
        /// &quot;,&quot;1370000****
        /// &quot;]</para>
        /// </summary>
        [NameInMap("PhoneNumberJson")]
        [Validation(Required=false)]
        public string PhoneNumberJson { get; set; }

        /// <summary>
        /// <para>The name of the text message signature.
        /// You can view the signature name in the <b>Signature Name</b> column on the <a href="https://dysms.console.aliyun.com/domestic/text/sign">Domestic Messages &gt; Signature Management</a> tab in the console. You can also call the <a href="https://www.alibabacloud.com/help/en/sms/developer-reference/api-dysmsapi-2017-05-25-querysmssignlist">QuerySmsSignList</a> operation to query the text message signature name.</para>
        /// <remarks>
        /// <para>The signature must be added and approved. The number of signatures must be the same as the number of mobile phone numbers, and the signatures must correspond to the mobile phone numbers one by one.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Alibaba Cloud&quot;, &quot;Alibaba Cloud 2&quot;]</para>
        /// </summary>
        [NameInMap("SignNameJson")]
        [Validation(Required=false)]
        public string SignNameJson { get; set; }

    }

}
