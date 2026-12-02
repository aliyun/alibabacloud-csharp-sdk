// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class GetSmsTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The Common scenarios content.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyun.com/">http://www.aliyun.com/</a></para>
        /// </summary>
        [NameInMap("ApplyScene")]
        [Validation(Required=false)]
        public string ApplyScene { get; set; }

        /// <summary>
        /// <para>The review information.</para>
        /// </summary>
        [NameInMap("AuditInfo")]
        [Validation(Required=false)]
        public GetSmsTemplateResponseBodyAuditInfo AuditInfo { get; set; }
        public class GetSmsTemplateResponseBodyAuditInfo : TeaModel {
            /// <summary>
            /// <para>The review time. The time is in the YYYY-MM-DD HH:mm:ss format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-03 11:20:34</para>
            /// </summary>
            [NameInMap("AuditDate")]
            [Validation(Required=false)]
            public string AuditDate { get; set; }

            /// <summary>
            /// <para>The reason for the review rejection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The template content contains typos</para>
            /// </summary>
            [NameInMap("RejectInfo")]
            [Validation(Required=false)]
            public string RejectInfo { get; set; }

        }

        /// <summary>
        /// <para>The status code of the request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OK: The request is successful.</description></item>
        /// <item><description>Other error codes: For more information, see <a href="https://help.aliyun.com/document_detail/101346.html">API error codes</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The time when the message template was created. The time is in the YYYY-MM-DD HH:mm:ss format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-06-03 10:02:34</para>
        /// </summary>
        [NameInMap("CreateDate")]
        [Validation(Required=false)]
        public string CreateDate { get; set; }

        [NameInMap("FileUrlList")]
        [Validation(Required=false)]
        public GetSmsTemplateResponseBodyFileUrlList FileUrlList { get; set; }
        public class GetSmsTemplateResponseBodyFileUrlList : TeaModel {
            [NameInMap("FileUrl")]
            [Validation(Required=false)]
            public List<string> FileUrl { get; set; }

        }

        /// <summary>
        /// <para>The type of the international or Hong Kong, Macao, and Taiwan template. When the <b>TemplateType</b> parameter is set to <b>3</b>, valid values of this parameter are:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: SMS notification.</description></item>
        /// <item><description><b>1</b>: Promotional message.</description></item>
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
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        [NameInMap("MoreDataFileUrlList")]
        [Validation(Required=false)]
        public GetSmsTemplateResponseBodyMoreDataFileUrlList MoreDataFileUrlList { get; set; }
        public class GetSmsTemplateResponseBodyMoreDataFileUrlList : TeaModel {
            [NameInMap("MoreDataFileUrl")]
            [Validation(Required=false)]
            public List<string> MoreDataFileUrl { get; set; }

        }

        /// <summary>
        /// <para>The ticket ID.</para>
        /// <para>This parameter is used by reviewers when querying the review. You must provide this ticket ID when requesting an expedited review.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2003019****</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public string OrderId { get; set; }

        /// <summary>
        /// <para>The associated message signature when the template is applied for.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud</para>
        /// </summary>
        [NameInMap("RelatedSignName")]
        [Validation(Required=false)]
        public string RelatedSignName { get; set; }

        /// <summary>
        /// <para>The application description of the message template, which is one of the reference information for template review.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Apply for a verification code template</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F655A8D5-B967-440B-8683-DAD6FF8DE990</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("SignInfoList")]
        [Validation(Required=false)]
        public GetSmsTemplateResponseBodySignInfoList SignInfoList { get; set; }
        public class GetSmsTemplateResponseBodySignInfoList : TeaModel {
            [NameInMap("SignInfoList")]
            [Validation(Required=false)]
            public List<GetSmsTemplateResponseBodySignInfoListSignInfoList> SignInfoList { get; set; }
            public class GetSmsTemplateResponseBodySignInfoListSignInfoList : TeaModel {
                [NameInMap("SaleSkuCode")]
                [Validation(Required=false)]
                public string SaleSkuCode { get; set; }

                [NameInMap("SignName")]
                [Validation(Required=false)]
                public string SignName { get; set; }

                [NameInMap("SkuName")]
                [Validation(Required=false)]
                public string SkuName { get; set; }

                [NameInMap("SkuStatus")]
                [Validation(Required=false)]
                public int? SkuStatus { get; set; }

            }

        }

        [NameInMap("SignList")]
        [Validation(Required=false)]
        public GetSmsTemplateResponseBodySignList SignList { get; set; }
        public class GetSmsTemplateResponseBodySignList : TeaModel {
            [NameInMap("SignList")]
            [Validation(Required=false)]
            public List<string> SignList { get; set; }

        }

        /// <summary>
        /// <para>The code of the message template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMS_20375****</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

        /// <summary>
        /// <para>The content of the message template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You are registering with your mobile phone number. The verification code is: ${code}. It is valid for 5 minutes</para>
        /// </summary>
        [NameInMap("TemplateContent")]
        [Validation(Required=false)]
        public string TemplateContent { get; set; }

        /// <summary>
        /// <para>The name of the message template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Verification code</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

        /// <summary>
        /// <para>The review status of the template. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Under review.</description></item>
        /// <item><description><b>1</b>: Approved.</description></item>
        /// <item><description><b>2</b>: Rejected. The reason for the rejection is returned. Refer to <a href="https://www.alibabacloud.com/help/en/sms/user-guide/causes-of-application-failures-and-suggestions">Suggestions for handling SMS review failures</a>, call the <a href="https://www.alibabacloud.com/help/en/sms/developer-reference/api-dysmsapi-2017-05-25-updatesmstemplate">UpdateSmsTemplate</a> operation, or modify the message template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description><b>10</b>: Review canceled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TemplateStatus")]
        [Validation(Required=false)]
        public string TemplateStatus { get; set; }

        /// <summary>
        /// <para>The template tag. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>2: Custom template created by the user.</para>
        /// </description></item>
        /// <item><description><para>3: Template provided by the system.</para>
        /// </description></item>
        /// <item><description><para>4: Test template.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TemplateTag")]
        [Validation(Required=false)]
        public int? TemplateTag { get; set; }

        /// <summary>
        /// <para>The message type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Verification code used to authenticate.</description></item>
        /// <item><description><b>1</b>: SMS notification.</description></item>
        /// <item><description><b>2</b>: Promotional message.</description></item>
        /// <item><description><b>3</b>: International or Hong Kong, Macao, and Taiwan message.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Only users who verify your identity - Enterprise account can apply for promotional messages and international or Hong Kong, Macao, and Taiwan messages. For details about the differences in privileges between individual and enterprise users, see <a href="https://www.alibabacloud.com/help/en/sms/user-guide/usage-notes">Usage notes</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("TemplateType")]
        [Validation(Required=false)]
        public string TemplateType { get; set; }

        /// <summary>
        /// <para>The template variable rules.</para>
        /// <para>For more information about the template variable rules, see <a href="https://www.alibabacloud.com/help/en/sms/templaterule-template-variable-parameter-filling-example">Sample document</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;code&quot;:&quot;characterWithNumber&quot;}</para>
        /// </summary>
        [NameInMap("VariableAttribute")]
        [Validation(Required=false)]
        public string VariableAttribute { get; set; }

        /// <summary>
        /// <para>The audit status of each carrier. This parameter is returned only for digital messages.</para>
        /// <para>The key represents the carrier. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>MOBILE_VENDOR: China Mobile.</para>
        /// </description></item>
        /// <item><description><para>TELECOM_VENDOR: China Telecom.</para>
        /// </description></item>
        /// <item><description><para>UNICOM_VENDOR: China Unicom.</para>
        /// </description></item>
        /// </list>
        /// <para>The value represents the audit status. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><para>0: Under review.</para>
        /// </description></item>
        /// <item><description><para>1: Approved.</para>
        /// </description></item>
        /// <item><description><para>2: Rejected.</para>
        /// </description></item>
        /// <item><description><para>15: Invalid.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;MOBILE_VENDOR&quot;: 0,
        ///     &quot;TELCOM_VENDOR&quot;: 0,
        ///     &quot;UNICOM_VENDOR&quot;: 0
        ///   }</para>
        /// </summary>
        [NameInMap("VendorAuditStatus")]
        [Validation(Required=false)]
        public Dictionary<string, object> VendorAuditStatus { get; set; }

    }

}
