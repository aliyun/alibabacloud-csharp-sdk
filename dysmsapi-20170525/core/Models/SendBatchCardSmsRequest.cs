// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class SendBatchCardSmsRequest : TeaModel {
        /// <summary>
        /// <para>The code of the card message template. On the <b>Card Message</b> <a href="https://dysms.console.aliyun.com/domestic/card">Template Management</a> page in the console, select a card message template code that has <b>passed the review</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CARD_SMS_3**5</para>
        /// </summary>
        [NameInMap("CardTemplateCode")]
        [Validation(Required=false)]
        public string CardTemplateCode { get; set; }

        /// <summary>
        /// <para>The actual values of the variables in the card message template. This parameter is required when the <b>CardTemplateCode</b> card message template contains variables.</para>
        /// <remarks>
        /// <para>If the JSON contains line breaks, process them according to the standard JSON protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;customurl&quot;:&quot;<a href="http://www.alibaba.com%22,%22dyncParams%22:%22%7B%22a%22:%22hello%22,%22b%22:%22world%22%7D%22%7D%5D">http://www.alibaba.com&quot;,&quot;dyncParams&quot;:&quot;{&quot;a&quot;:&quot;hello&quot;,&quot;b&quot;:&quot;world&quot;}&quot;}]</a></para>
        /// </summary>
        [NameInMap("CardTemplateParamJson")]
        [Validation(Required=false)]
        public string CardTemplateParamJson { get; set; }

        /// <summary>
        /// <para>The code of the fallback digital message template. This parameter is required when <b>FallbackType</b> is set to <b>DIGITALSMS</b> for fallback to digital messages.</para>
        /// <para>You can view the digital message template list on the <b>Domestic Digital Message</b> <a href="https://dysms.console.aliyun.com/domestic/digit">Template Management</a> page in the console.</para>
        /// <remarks>
        /// <para>The template must be added and approved.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>DIGITAL_SMS_23408****</para>
        /// </summary>
        [NameInMap("DigitalTemplateCode")]
        [Validation(Required=false)]
        public string DigitalTemplateCode { get; set; }

        /// <summary>
        /// <para>The actual values of the variables in the digital message template. This parameter is required when the <b>DigitalTemplateCode</b> fallback digital message template contains variables.</para>
        /// <remarks>
        /// <para>If the JSON contains line breaks, process them according to the standard JSON protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;a&quot;:1,&quot;b&quot;:2},{&quot;a&quot;:9,&quot;b&quot;:8}]</para>
        /// </summary>
        [NameInMap("DigitalTemplateParamJson")]
        [Validation(Required=false)]
        public string DigitalTemplateParamJson { get; set; }

        /// <summary>
        /// <para>The fallback type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>SMS</b>: Falls back to text messages for phone numbers that do not support card messages.</description></item>
        /// <item><description><b>DIGITALSMS</b>: Falls back to digital messages for phone numbers that do not support card messages.</description></item>
        /// <item><description><b>NONE</b>: No fallback is required.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMS</para>
        /// </summary>
        [NameInMap("FallbackType")]
        [Validation(Required=false)]
        public string FallbackType { get; set; }

        /// <summary>
        /// <para>The ID reserved for the caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16545681783595370</para>
        /// </summary>
        [NameInMap("OutId")]
        [Validation(Required=false)]
        public string OutId { get; set; }

        /// <summary>
        /// <para>The phone numbers to receive the messages.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;1390000****&quot;,&quot;1370000****&quot;]</para>
        /// </summary>
        [NameInMap("PhoneNumberJson")]
        [Validation(Required=false)]
        public string PhoneNumberJson { get; set; }

        /// <summary>
        /// <para>The signature names for the messages.
        /// You can call the <a href="https://help.aliyun.com/document_detail/419282.html">QuerySmsSignList</a> operation to query signatures applied for under the current account, or view the signature list in the <a href="https://dysms.console.aliyun.com/domestic/text/sign">SMS Service console</a>.</para>
        /// <remarks>
        /// <para>The signatures must be added and approved. The number of signatures must be the same as the number of phone numbers, and they must correspond one-to-one.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Alibaba Cloud&quot;,&quot;Alibaba&quot;]</para>
        /// </summary>
        [NameInMap("SignNameJson")]
        [Validation(Required=false)]
        public string SignNameJson { get; set; }

        /// <summary>
        /// <para>The code of the fallback text message template. This parameter is required when <b>FallbackType</b> is set to <b>SMS</b> for fallback to text messages.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> operation to query templates applied for under the current account, or view the template list in the <a href="https://dysms.console.aliyun.com/domestic/text/template">SMS Service console</a>.</para>
        /// <remarks>
        /// <para>The template must be added and approved.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>SMS_23425****</para>
        /// </summary>
        [NameInMap("SmsTemplateCode")]
        [Validation(Required=false)]
        public string SmsTemplateCode { get; set; }

        /// <summary>
        /// <para>The actual values of the variables in the text message template. This parameter is required when the <b>SmsTemplateCode</b> fallback text message template contains variables.</para>
        /// <remarks>
        /// <para>If the JSON contains line breaks, process them according to the standard JSON protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;a&quot;:1,&quot;b&quot;:2},{&quot;a&quot;:9,&quot;b&quot;:8}]</para>
        /// </summary>
        [NameInMap("SmsTemplateParamJson")]
        [Validation(Required=false)]
        public string SmsTemplateParamJson { get; set; }

        /// <summary>
        /// <para>The upstream message extension code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;6&quot;,&quot;6&quot;]</para>
        /// </summary>
        [NameInMap("SmsUpExtendCodeJson")]
        [Validation(Required=false)]
        public string SmsUpExtendCodeJson { get; set; }

        /// <summary>
        /// <para>The code of the custom content template.</para>
        /// <para>The custom content is sent to the terminal in the format of the selected text message template plus the card parsing link. Log on to the <a href="https://dysms.console.aliyun.com/overview">SMS Service console</a>, select <b>Domestic Messages</b> or <b>International/Hong Kong, Macao, and Taiwan Messages</b>, and view the <b>Template CODE</b> on the <b>Template Management</b> page.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The template must be added and approved. When sending international/Hong Kong, Macao, and Taiwan messages, use the corresponding international message template.</description></item>
        /// <item><description>For example, if the selected text message template content is: You have a message to view, and the card parsing link is: <c>1*.cn/2**d</c>, the final delivered content is: <c>You have a message to view 1*.cn/2**d</c>. Test and control the character count before sending.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>SMS_20375****</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

        /// <summary>
        /// <para>The actual values of the variables in the custom content template. This parameter is required when the <b>TemplateCode</b> contains a message template with variables.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the JSON contains line breaks, process them according to the standard JSON protocol.</description></item>
        /// <item><description>The number of template variable values must be the same as the number of phone numbers and signatures, and they must correspond one-to-one. This indicates that the message with the corresponding signature is sent to the specified phone number, and the variables in the message template are replaced with the corresponding values.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;name&quot;:&quot;TemplateParamJson&quot;},{&quot;name&quot;:&quot;TemplateParamJson&quot;}]</para>
        /// </summary>
        [NameInMap("TemplateParamJson")]
        [Validation(Required=false)]
        public string TemplateParamJson { get; set; }

    }

}
