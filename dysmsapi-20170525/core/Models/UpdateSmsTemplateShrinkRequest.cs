// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class UpdateSmsTemplateShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The business scenario.</para>
        /// <list type="bullet">
        /// <item><description>If the scenario of the SMS signature associated with the template is &quot;Online APP&quot;, <c>ApplySceneContent</c> must be an app link that starts with <c>http://</c> or <c>https://</c>.</description></item>
        /// <item><description>If the scenario of the SMS signature associated with the template is &quot;Registered trademark name&quot; or &quot;Enterprise or public institution name&quot;, <c>ApplySceneContent</c> is required.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyun.com/">http://www.aliyun.com/</a></para>
        /// </summary>
        [NameInMap("ApplySceneContent")]
        [Validation(Required=false)]
        public string ApplySceneContent { get; set; }

        /// <summary>
        /// <para>The international or Chinese Hong Kong, Chinese Macao, or Chinese Taiwan template type. When the <b>TemplateType</b> parameter is set to <b>3</b>, set this parameter for international or Chinese Hong Kong, Chinese Macao, or Chinese Taiwan templates. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: SMS notification.</description></item>
        /// <item><description><b>1</b>: Promotional SMS.</description></item>
        /// <item><description><b>2</b>: Verification code.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("IntlType")]
        [Validation(Required=false)]
        public int? IntlType { get; set; }

        /// <summary>
        /// <para>Additional materials. You can upload supplementary business proof files or business screenshots to help reviewers understand your business details. If the SMS template you are applying for is a promotional SMS (TemplateType is 2), upload user authorization proof materials. For details, see <a href="https://help.aliyun.com/document_detail/312341.html">User authorization proof material upload specifications</a>.</para>
        /// </summary>
        [NameInMap("MoreData")]
        [Validation(Required=false)]
        public string MoreDataShrink { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The SMS signature associated with the template application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud</para>
        /// </summary>
        [NameInMap("RelatedSignName")]
        [Validation(Required=false)]
        public string RelatedSignName { get; set; }

        /// <summary>
        /// <para>Describe the business scenario in which you use SMS or provide an online link to the business scenario. Provide a complete SMS example with variable content filled in. Complete information helps improve the template review pass rate. If you do not fill in the information as required or leave it empty, the template review may be affected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Verification code for login scenario</para>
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
        /// <para>The Short Message Service specification code. Only verification code type templates support selecting an SMS service specification.</para>
        /// </summary>
        [NameInMap("SaleSkuCode")]
        [Validation(Required=false)]
        public string SaleSkuCode { get; set; }

        /// <summary>
        /// <para>The code of the template that failed the review. You can view the codes of templates that failed the review on the <a href="https://dysms.console.aliyun.com/domestic/text/template">China Mainland Messages &gt; Template Management</a> tab in the console. You can also call the <a href="~~QuerySmsTemplateList~~">QuerySmsTemplateList</a> operation to query the codes of templates that failed the review.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMS_152550****</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

        /// <summary>
        /// <para>The template content. The content can be up to 500 characters in length.</para>
        /// <para>The template content and variable content must comply with the <a href="https://help.aliyun.com/document_detail/463161.html">SMS template specifications</a>. Otherwise, the template will fail the review. You can also view common template examples on the <a href="https://dysms.console.aliyun.com/domestic/text/template/add">Apply for Template</a> page. Using example templates can improve the review efficiency and success rate. For variable specifications, see <a href="https://help.aliyun.com/document_detail/2806243.html">TemplateContent parameter variable specifications</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You are applying for mobile registration. The verification code is ${code}, valid for 5 minutes!</para>
        /// </summary>
        [NameInMap("TemplateContent")]
        [Validation(Required=false)]
        public string TemplateContent { get; set; }

        /// <summary>
        /// <para>The template name. The name can be up to 30 characters in length. You can view the names of templates that failed the review on the <a href="https://dysms.console.aliyun.com/domestic/text/template">China Mainland Messages &gt; Template Management</a> tab in the console. You can also call the <a href="~~QuerySmsTemplateList~~">QuerySmsTemplateList</a> operation to query the names of SMS templates that failed the review.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Verification code template</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

        /// <summary>
        /// <para>The template variable rules. For information about how to fill in variable rules, see the <a href="https://help.aliyun.com/document_detail/2806243.html">example documentation</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;code&quot;:&quot;characterWithNumber&quot;}</para>
        /// </summary>
        [NameInMap("TemplateRule")]
        [Validation(Required=false)]
        public string TemplateRule { get; set; }

        /// <summary>
        /// <para>The SMS type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Verification code.</description></item>
        /// <item><description><b>1</b>: SMS notification.</description></item>
        /// <item><description><b>2</b>: Promotional SMS.</description></item>
        /// <item><description><b>3</b>: International or Chinese Hong Kong, Chinese Macao, or Chinese Taiwan message.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Only enterprise-authenticated users can apply for promotional SMS and international or Chinese Hong Kong, Chinese Macao, or Chinese Taiwan messages. For details about the differences between individual and enterprise user privileges, see <a href="https://www.alibabacloud.com/help/en/sms/user-guide/usage-notes">Usage notes</a>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("TemplateType")]
        [Validation(Required=false)]
        public int? TemplateType { get; set; }

        /// <summary>
        /// <remarks>
        /// <para>Warning: 
        /// To manage SMS content security, SMS content that contains traffic-driving information such as phone numbers and links may be blocked by carriers, resulting in delivery failures. Avoid including such information in SMS templates to reduce the risk of delivery failures.</para>
        /// </remarks>
        /// <para>The JSON string of the traffic-driving information list.</para>
        /// <remarks>
        /// <para>Notice: The value is in JSON format. Convert it to a string before passing it in.</para>
        /// </remarks>
        /// <h3>1. Field description:</h3>
        /// <para>{
        ///     &quot;trafficDrivingType&quot;:&quot;Traffic-driving type&quot;,
        ///     &quot;trafficDrivingContent&quot;:&quot;Traffic-driving content&quot;,
        ///     &quot;variableName&quot;:&quot;Variable name&quot;,
        ///     &quot;companyName&quot;:&quot;Enterprise or public institution name&quot;,
        ///     &quot;organizationCode&quot;:&quot;Unified social credit code&quot;,
        ///     &quot;icpNo&quot;:&quot;ICP filing/license number&quot;,
        ///     &quot;icpPicOssKey&quot;:&quot;ICP filing screenshot OssKey&quot;,
        ///     &quot;companyDifferentFromSignQuaReason&quot;:&quot;Reason why the enterprise or public institution name differs from the signature qualification&quot;
        /// }</para>
        /// <h3>2. Precautions:</h3>
        /// <list type="bullet">
        /// <item><description><para>If the value is not a variable, do not pass in variableName.</para>
        /// </description></item>
        /// <item><description><para>If the enterprise or public institution name differs from the enterprise or public institution name in the signature qualification, pass in companyDifferentFromSignQuaReason.</para>
        /// </description></item>
        /// <item><description><para>If trafficDrivingType=DOMAIN, pass in all parameters.</para>
        /// </description></item>
        /// <item><description><para>If trafficDrivingType is set to other values, pass in trafficDrivingType, trafficDrivingContent, variableName (as needed), companyName, organizationCode, and companyDifferentFromSignQuaReason (as needed).</para>
        /// </description></item>
        /// </list>
        /// <h3>3. Enumeration values for trafficDrivingType:</h3>
        /// <remarks>
        /// <para>Warning: Due to regulatory requirements, mobile phone numbers are not supported.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>DOMAIN: Domain name link.</description></item>
        /// <item><description>FIXED_PHONE: Landline phone number.</description></item>
        /// <item><description>400_PHONE: Phone number starting with 400.</description></item>
        /// <item><description>800_PHONE: Phone number starting with 800.</description></item>
        /// <item><description>95_PHONE: Phone number starting with 95.</description></item>
        /// <item><description>96_PHONE: Phone number starting with 96.</description></item>
        /// <item><description>1_PHONE: Phone number starting with 1, 3 to 8 digits.</description></item>
        /// <item><description>OTHER_PHONE: Other phone numbers.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;trafficDrivingType&quot;:&quot;DOMAIN&quot;,&quot;trafficDrivingContent&quot;:&quot;aliyun.com&quot;,&quot;companyName&quot;:&quot;Alibaba Cloud Computing Co., Ltd.&quot;,&quot;organizationCode&quot;:&quot;91330<b><b>73959654P&quot;,&quot;icpNo&quot;:&quot;ZheB2-20</b></b>01-4&quot;,&quot;icpPicOssKey&quot;:&quot;db7784d8-cb0c-498f-<b><b>-295f1ad6d665_mf29l7nf.png&quot;,&quot;companyDifferentFromSignQuaReason&quot;:&quot;This is an explanatory note&quot;},{&quot;trafficDrivingType&quot;:&quot;1_PHONE&quot;,&quot;trafficDrivingContent&quot;:&quot;1</b>86&quot;,&quot;variableName&quot;:&quot;my1Phone&quot;,&quot;companyName&quot;:&quot;Alibaba Cloud Computing Co., Ltd.&quot;,&quot;organizationCode&quot;:&quot;91330**</b>73959654P&quot;,&quot;companyDifferentFromSignQuaReason&quot;:&quot;This is an explanatory note&quot;}]</para>
        /// </summary>
        [NameInMap("TrafficDriving")]
        [Validation(Required=false)]
        public string TrafficDriving { get; set; }

    }

}
