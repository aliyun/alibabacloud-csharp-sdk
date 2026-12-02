// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class CreateRCSTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The message signature name.</para>
        /// <list type="bullet">
        /// <item><description><para>Text template: You can specify multiple signatures. Separate multiple signatures with commas (,).</para>
        /// </description></item>
        /// <item><description><para>Rich media template: You can specify only one signature.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud 1,Alibaba Cloud 2</para>
        /// </summary>
        [NameInMap("RelatedSignNames")]
        [Validation(Required=false)]
        public string RelatedSignNames { get; set; }

        /// <summary>
        /// <para>The template content.</para>
        /// <list type="bullet">
        /// <item><description><para>For a plain text template, the value is a string.</para>
        /// </description></item>
        /// <item><description><para>For a rich media template, the value is in JSON format or the full variable mode ${Content}. The rich media JSON structure includes a Cards array and a Layout object. For more information, see the TemplateContent rich media template JSON structure below.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Dear user ${username}, your account ${account} has reached the daily sending limit today</para>
        /// </summary>
        [NameInMap("TemplateContent")]
        [Validation(Required=false)]
        public string TemplateContent { get; set; }

        /// <summary>
        /// <para>The templatetype. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PLAIN_TEXT</b>: plain text template.</description></item>
        /// <item><description><b>RICH_MEDIA</b>: rich media template.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RICH_MEDIA</para>
        /// </summary>
        [NameInMap("TemplateFormat")]
        [Validation(Required=false)]
        public string TemplateFormat { get; set; }

        /// <summary>
        /// <para>The floating menu in JSON format. You must pass the complete floating menu JSON with suggestions as the root field, such as {&quot;suggestions&quot;:[...]}. For the specific structure and field constraints, see the TemplateMenu floating menu syntax description in the supplementary description of request parameters.</para>
        /// <list type="bullet">
        /// <item><description>The full variable mode is supported. That is, TemplateMenu is set to ${param_key}. The variable type must be MENU_ANY, and the variable must exclusively occupy the entire value of TemplateMenu. Concatenation is not allowed.</description></item>
        /// <item><description>The embedded menu Cards[].CardMenu within a card also supports the MENU_ANY full variable.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;suggestions&quot;:[{&quot;action&quot;:{&quot;dialerAction&quot;:{&quot;dialPhoneNumber&quot;:{&quot;phoneNumber&quot;:&quot;+8617928222350&quot;}},&quot;displayText&quot;:&quot;Call a phone number&quot;,&quot;postback&quot;:{&quot;data&quot;:&quot;set_by_chatbot_open_dialer&quot;}}}]}</para>
        /// </summary>
        [NameInMap("TemplateMenu")]
        [Validation(Required=false)]
        public string TemplateMenu { get; set; }

        /// <summary>
        /// <para>The template name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMS threshold alert template</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

        /// <summary>
        /// <para>The template variable rules in JSON format. The rules must correspond one-to-one with the variables in the template content. The format is {&quot;Variable name 1&quot;:&quot;Variable type 1&quot;,&quot;Variable name 2&quot;:&quot;Variable type 2&quot;}. Valid values for the variable type:</para>
        /// <list type="bullet">
        /// <item><description><b>ANY</b>: any text variable. Used for Card.Title, Card.Description, or plain text template content. It can be concatenated with constants or other variables.</description></item>
        /// <item><description><b>MEDIA</b>: asset code variable. It must exclusively occupy the entire value of the MediaCode field and cannot be concatenated. The value is the asset code (assetCode).</description></item>
        /// <item><description><b>MENU_ANY</b>: floating menu full variable. It must exclusively occupy the entire value of TemplateMenu or CardMenu within a card. For example, if TemplateMenu is set to ${menu}, it cannot be concatenated. You must pass the complete menu JSON when sending the message.</description></item>
        /// <item><description><b>RCS_ANY</b>: rich media full variable. It must exclusively occupy the entire TemplateContent. That is, TemplateContent is set to ${Content} and cannot be concatenated.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;title&quot;:&quot;ANY&quot;,&quot;mediaCode&quot;:&quot;MEDIA&quot;,&quot;menu&quot;:&quot;MENU_ANY&quot;}</para>
        /// </summary>
        [NameInMap("TemplateRule")]
        [Validation(Required=false)]
        public string TemplateRule { get; set; }

        /// <summary>
        /// <para>The message type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: verification code.</description></item>
        /// <item><description><b>1</b>: notification message.</description></item>
        /// <item><description><b>2</b>: promotional message.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("TemplateType")]
        [Validation(Required=false)]
        public long? TemplateType { get; set; }

    }

}
