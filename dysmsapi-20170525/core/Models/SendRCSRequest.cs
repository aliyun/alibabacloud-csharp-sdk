// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class SendRCSRequest : TeaModel {
        /// <summary>
        /// <para>The fallback configuration for 5G messages. Pass a JSON string to specify the time threshold, target template, and template variables for falling back to text messages.</para>
        /// <para>If <c>FallbackStrategy</c> is omitted, the message does not fall back to a text message after a 5G message sending failure.</para>
        /// <list type="bullet">
        /// <item><description><c>fallbackTimeThreshold</c> (Object, optional): The fallback time threshold. If <c>FallbackStrategy</c> is passed but this field is omitted, the default relative time of 120 minutes is used. If this field is passed, both <c>type</c> and <c>value</c> are required.<list type="bullet">
        /// <item><description><c>type</c> (String): Set to <c>RELATIVE</c> for relative time, or <c>ABSOLUTE</c> for absolute time.</description></item>
        /// <item><description><c>value</c>: If <c>type</c> is <c>RELATIVE</c>, pass an integer from 1 to 4320, in minutes. If <c>type</c> is <c>ABSOLUTE</c>, pass a string in the <c>yyyy-MM-dd HH:mm:ss</c> format.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><c>fallbackPolicies</c> (Array, required): The fallback policies. The current list length must be 1. List elements contain the following fields:<list type="bullet">
        /// <item><description><c>priority</c> (Integer, optional): The fallback priority. Currently fixed to 1. Other values are processed as 1.</description></item>
        /// <item><description><c>targetSmsType</c> (String, required): The target fallback type. Currently, only <c>SMS</c> (text message) is supported.</description></item>
        /// <item><description><c>targetTemplateCode</c> (String, required): The code of the text message template used for fallback.</description></item>
        /// <item><description><c>templateVariables</c> (Object, optional): The key-value pairs of the fallback template variables. The key names must match the variable names in the template. The system passes them through with the original key names.</description></item>
        /// <item><description><c>extraParams</c> (Object, optional): The extended parameters. For example, provide the signature name through <c>signName</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;fallbackTimeThreshold&quot;: {
        ///     &quot;type&quot;: &quot;RELATIVE&quot;,
        ///     &quot;value&quot;: 120
        ///   },
        ///   &quot;fallbackPolicies&quot;: [
        ///     {
        ///       &quot;priority&quot;: 1,
        ///       &quot;targetSmsType&quot;: &quot;SMS&quot;,
        ///       &quot;targetTemplateCode&quot;: &quot;SMS_123456&quot;,
        ///       &quot;templateVariables&quot;: {
        ///         &quot;code&quot;: &quot;1234&quot;
        ///       }
        ///     }
        ///   ]
        /// }</para>
        /// </summary>
        [NameInMap("FallbackStrategy")]
        [Validation(Required=false)]
        public string FallbackStrategy { get; set; }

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
        /// <para>The name of the SMS signature.</para>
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
        /// <para>The template parameters in JSON format, such as {&quot;username&quot;:&quot;Li&quot;,&quot;account&quot;:&quot;1001112&quot;}.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;username&quot;:&quot;Li&quot;,&quot;account&quot;:&quot;1001112&quot;}</para>
        /// </summary>
        [NameInMap("TemplateParam")]
        [Validation(Required=false)]
        public string TemplateParam { get; set; }

    }

}
