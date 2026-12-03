// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class SingleSendMailAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The sender address configured in the console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test***@example.net</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The address type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: random account</description></item>
        /// <item><description>1: sender address</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AddressType")]
        [Validation(Required=false)]
        public int? AddressType { get; set; }

        /// <summary>
        /// <para>Supported only by the new SDK version. OpenAPI and signature mechanisms are not supported. For more information, see <a href="https://help.aliyun.com/document_detail/2937843.html">How do I send emails with attachments by using the SDK?</a>.</para>
        /// </summary>
        [NameInMap("Attachments")]
        [Validation(Required=false)]
        public List<SingleSendMailAdvanceRequestAttachments> Attachments { get; set; }
        public class SingleSendMailAdvanceRequestAttachments : TeaModel {
            /// <summary>
            /// <para>Supported only by the new SDK version. OpenAPI and signature mechanisms are not supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test.txt</para>
            /// </summary>
            [NameInMap("AttachmentName")]
            [Validation(Required=false)]
            public string AttachmentName { get; set; }

            /// <summary>
            /// <para>Supported only by the new SDK version. OpenAPI and signature mechanisms are not supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>C:\Users\Downloads\test.txt</para>
            /// </summary>
            [NameInMap("AttachmentUrl")]
            [Validation(Required=false)]
            public Stream AttachmentUrlObject { get; set; }

        }

        /// <summary>
        /// <list type="bullet">
        /// <item><description>The list of blind carbon copy (BCC) recipients for the email.</description></item>
        /// <item><description>The system sends a copy with the same content as the main email to each BCC address. The BCC information is invisible to all recipients, including ToAddress and BccAddress.</description></item>
        /// <item><description>To protect the privacy of BCC recipients, email tracking features are disabled by default for emails sent to BCC recipients. This means that the system does not record behavioral data such as open rates and click-through rates for BCC emails. However, the billing for the sending volume, sending details, and sending status statistics are the same as those for normal emails.</description></item>
        /// <item><description>You can specify up to two BCC recipients for each sending task.</description></item>
        /// </list>
        /// <para>Note: The SingleSendMail operation does not have a Cc field. If you need to use CC, use the SMTP sending method.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:1@example.com">1@example.com</a>,<a href="mailto:2@example.com">2@example.com</a></para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("BccAddress")]
        [Validation(Required=false)]
        public string BccAddress { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the data tracking feature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Enables the data tracking feature.</description></item>
        /// <item><description>0: Disables the data tracking feature. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ClickTrace")]
        [Validation(Required=false)]
        public string ClickTrace { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable domain-level authentication. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true</description></item>
        /// <item><description>false</description></item>
        /// </list>
        /// <para>This parameter is used only for domain-level authentication. Ignore this parameter for sender address-level authentication.</para>
        /// <ol>
        /// <item><description><para>Create the <a href="mailto:domain-auth-created-by-system@example.com">domain-auth-created-by-system@example.com</a> address in the console. Keep the prefix before @ fixed and use your own domain name as the suffix.</para>
        /// </description></item>
        /// <item><description></description></item>
        /// </ol>
        /// <para><b>API scenario</b></para>
        /// <para>Set AccountName to the custom sender address of the domain name. The recipient sees the custom sender address as the sender.</para>
        /// <para><b>SMTP scenario</b></para>
        /// <para>a. Call the ModifyPWByDomain operation to set the domain name password.</para>
        /// <para>b. Use the domain name and the set password for authentication. Pass the custom address, such as <a href="mailto:user@example.com">user@example.com</a>, as the actual sender mailfrom. The recipient sees <a href="mailto:user@example.com">user@example.com</a> as the sender.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DomainAuth")]
        [Validation(Required=false)]
        public bool? DomainAuth { get; set; }

        /// <summary>
        /// <para>The sender alias. The alias must be less than 15 characters in length.</para>
        /// <para>For example, if the sender alias is set to &quot;Jane&quot; and the sender address is test***@example.net, the recipient sees the sender address as &quot;Jane&quot; test***@example.net.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Jane</para>
        /// </summary>
        [NameInMap("FromAlias")]
        [Validation(Required=false)]
        public string FromAlias { get; set; }

        /// <summary>
        /// <para>The email header settings.</para>
        /// <para>Both standard and non-standard fields must comply with the syntax requirements for headers in the standard. You can pass up to 10 headers through the headers field when sending emails by calling API operations. Headers that exceed the limit are ignored. SMTP has no limit.</para>
        /// <ol>
        /// <item><description><para>Standard fields: Message-ID, List-Unsubscribe, and List-Unsubscribe-Post. Standard fields overwrite the original values in the email header.</para>
        /// </description></item>
        /// <item><description><para>Non-standard fields: case-insensitive.
        /// a. Fields that start with X-User-: not pushed to EventBridge (EB) or Message Service (MNS). This is required only for API operations. SMTP allows any custom fields.
        /// b. Fields that start with X-User-Notify-: pushed to EB and MNS. Supported by both API operations and SMTP.</para>
        /// </description></item>
        /// </ol>
        /// <para>When pushed to EB or MNS, the header field contains these fields.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;Message-ID&quot;: &quot;<a href="mailto:d52ce63e-a0d5-4f95-b6a9-e1256a44f5fb@example.net">d52ce63e-a0d5-4f95-b6a9-e1256a44f5fb@example.net</a>&quot;,
        ///       &quot;X-User-UID1&quot;: &quot;UID-1-000001&quot;,
        ///       &quot;X-User-UID2&quot;: &quot;UID-2-000001&quot;,
        ///       &quot;X-User-Notify-UID1&quot;: &quot;UID-3-000001&quot;,
        ///       &quot;X-User-Notify-UID2&quot;: &quot;UID-4-000001&quot;</para>
        /// <para>}</para>
        /// </summary>
        [NameInMap("Headers")]
        [Validation(Required=false)]
        public string Headers { get; set; }

        /// <summary>
        /// <para>The HTML body of the email.
        /// Note:</para>
        /// <ol>
        /// <item><description>If TemplateId is specified, this parameter is optional. If both are specified, the template body is used.</description></item>
        /// <item><description>If TemplateId is not specified, you must specify either HtmlBody or TextBody based on the email content type.</description></item>
        /// </ol>
        /// <list type="bullet">
        /// <item><description>The size limit for URL parameters is approximately 80 KB.</description></item>
        /// <item><description>The size limit for body parameters in the new SDK version is approximately 8 MB. This applies to Java SDK 1.4.0 and later, Python 3 SDK 1.4.0 and later, and PHP SDK 1.4.0 and later.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>body</para>
        /// </summary>
        [NameInMap("HtmlBody")]
        [Validation(Required=false)]
        public string HtmlBody { get; set; }

        /// <summary>
        /// <para>The ID of the independent IP address pool. Users who have purchased independent IP addresses can use this parameter to specify the outbound IP address for the current email sending task. For more information, see <a href="https://help.aliyun.com/document_detail/2932088.html">Independent IP addresses</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e4xxxxxe-4xx0-4xx3-8xxa-74cxxxxx1cef</para>
        /// </summary>
        [NameInMap("IpPoolId")]
        [Validation(Required=false)]
        public string IpPoolId { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The reply-to address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test2***@example.net</para>
        /// </summary>
        [NameInMap("ReplyAddress")]
        [Validation(Required=false)]
        public string ReplyAddress { get; set; }

        /// <summary>
        /// <para>The alias of the reply-to address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Jane</para>
        /// </summary>
        [NameInMap("ReplyAddressAlias")]
        [Validation(Required=false)]
        public string ReplyAddressAlias { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the reply-to address configured in the console. The reply-to address must be verified. Valid values: true and false.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ReplyToAddress")]
        [Validation(Required=false)]
        public bool? ReplyToAddress { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The subject of the email. The subject can be up to 256 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Subject</para>
        /// </summary>
        [NameInMap("Subject")]
        [Validation(Required=false)]
        public string Subject { get; set; }

        /// <summary>
        /// <para>The tag created in the DirectMail console to classify sent email batches. You can use tags to query the sending status of each email batch. If the email tracking feature is enabled, a tag is required for sending emails. The tag must be 1 to 128 characters in length and can contain letters, digits, underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("TagName")]
        [Validation(Required=false)]
        public string TagName { get; set; }

        /// <summary>
        /// <para>The template information for sending emails.</para>
        /// <para>When a template is used for sending, the values of Subject, HtmlBody, and TextBody are ignored.</para>
        /// </summary>
        [NameInMap("Template")]
        [Validation(Required=false)]
        public SingleSendMailAdvanceRequestTemplate Template { get; set; }
        public class SingleSendMailAdvanceRequestTemplate : TeaModel {
            /// <summary>
            /// <para>The template variables and values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;name&quot;:&quot;Tom&quot;,&quot;age&quot;:&quot;22&quot;}</para>
            /// </summary>
            [NameInMap("TemplateData")]
            [Validation(Required=false)]
            public Dictionary<string, string> TemplateData { get; set; }

            /// <summary>
            /// <para>The template ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

        }

        /// <summary>
        /// <para>The text body of the email.</para>
        /// <para>Note:</para>
        /// <ol>
        /// <item><description>If TemplateId is specified, this parameter is optional. If both are specified, the template body is used.</description></item>
        /// <item><description>If TemplateId is not specified, you must specify either HtmlBody or TextBody based on the email content type.</description></item>
        /// </ol>
        /// <list type="bullet">
        /// <item><description>The size limit for URL parameters is approximately 80 KB.</description></item>
        /// <item><description>The size limit for body parameters in the new SDK version is approximately 8 MB. This applies to Java SDK 1.4.0 and later, Python 3 SDK 1.4.0 and later, and PHP SDK 1.4.0 and later.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>body</para>
        /// </summary>
        [NameInMap("TextBody")]
        [Validation(Required=false)]
        public string TextBody { get; set; }

        /// <summary>
        /// <para>The recipient addresses. You can separate multiple email addresses with commas (,). A maximum of 100 addresses are supported, including email groups.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test1***@example.net</para>
        /// </summary>
        [NameInMap("ToAddress")]
        [Validation(Required=false)]
        public string ToAddress { get; set; }

        /// <summary>
        /// <para>The filtering level. For more information, see <a href="https://help.aliyun.com/document_detail/2689048.html">Unsubscribe link generation and filtering mechanism</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>disabled: no filtering</description></item>
        /// <item><description>default: uses the default policy. Batch addresses are filtered at the sender address level.</description></item>
        /// <item><description>mailfrom: filtered at the sender address level</description></item>
        /// <item><description>mailfrom_domain: filtered at the sender domain name level</description></item>
        /// <item><description>edm_id: filtered at the account level</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>mailfrom_domain</para>
        /// </summary>
        [NameInMap("UnSubscribeFilterLevel")]
        [Validation(Required=false)]
        public string UnSubscribeFilterLevel { get; set; }

        /// <summary>
        /// <para>The type of the unsubscribe link. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>disabled: does not generate an unsubscribe link</description></item>
        /// <item><description>default: uses the default policy. An unsubscribe link is generated when a batch sender address sends emails to specific domain names, such as those containing the keywords &quot;gmail&quot;, &quot;yahoo&quot;, &quot;google&quot;, &quot;aol.com&quot;, &quot;hotmail&quot;, &quot;outlook&quot;, and &quot;ymail.com&quot;. For more information, see <a href="https://help.aliyun.com/document_detail/2689048.html">Unsubscribe link generation and filtering mechanism</a>. The display language is automatically identified based on the recipient&quot;s browser settings.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("UnSubscribeLinkType")]
        [Validation(Required=false)]
        public string UnSubscribeLinkType { get; set; }

    }

}
