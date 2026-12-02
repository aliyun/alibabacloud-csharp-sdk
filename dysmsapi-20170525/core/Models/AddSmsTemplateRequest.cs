// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class AddSmsTemplateRequest : TeaModel {
        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The description of the SMS template application. The description can be up to 100 characters in length.</para>
        /// <para>The description serves as reference information for template review. A complete description helps reviewers understand your business scenario and improves review efficiency. Guidelines:</para>
        /// <list type="bullet">
        /// <item><description>Provide the usage scenario of your launched business.</description></item>
        /// <item><description>Provide real-scenario SMS examples that reflect your business scenario.</description></item>
        /// <item><description>Provide the parameter values of variables and describe the business scenario and the reason for selecting the variable attributes in detail.</description></item>
        /// <item><description>Provide the website link, ICP-filed domain name, or app marketplace download link of your actual business.</description></item>
        /// <item><description>For logon scenarios, provide a test account and password.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Apply for verification code SMS.</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The template content. The content can be up to 500 characters in length.</para>
        /// <para>The template content and variable content must comply with the <a href="https://help.aliyun.com/document_detail/463161.html">SMS template specifications</a>. Otherwise, the template will fail the review. You can also view common template examples on the <a href="https://dysms.console.aliyun.com/domestic/text/template/add">Apply for template</a> page. Using example templates can improve the review efficiency and approval rate. For more information about variable specifications, see <a href="https://help.aliyun.com/document_detail/2806243.html">TemplateContent parameter variable specifications</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You are applying for mobile registration. The verification code is ${code}, valid for 5 minutes.</para>
        /// </summary>
        [NameInMap("TemplateContent")]
        [Validation(Required=false)]
        public string TemplateContent { get; set; }

        /// <summary>
        /// <para>The template name. The name can be up to 30 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Verification code.</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

        /// <summary>
        /// <para>The SMS type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: authenticate.</description></item>
        /// <item><description><b>1</b>: SMS notification.</description></item>
        /// <item><description><b>2</b>: promotional SMS.</description></item>
        /// <item><description><b>3</b>: international/Hong Kong, Macao, and Taiwan message.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Only users who verify your identity - Enterprise account can apply for promotional SMS messages and international/Hong Kong, Macao, and Taiwan messages. For details about the differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Before you begin</a>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("TemplateType")]
        [Validation(Required=false)]
        public int? TemplateType { get; set; }

    }

}
