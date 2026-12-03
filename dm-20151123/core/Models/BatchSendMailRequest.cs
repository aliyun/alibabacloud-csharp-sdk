// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class BatchSendMailRequest : TeaModel {
        /// <summary>
        /// <para>The sender address configured in the console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:test@example.com">test@example.com</a></para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Random account.</description></item>
        /// <item><description>1: Sender address.</description></item>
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
        /// <para>Specifies whether to enable data tracking. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Enabled.</description></item>
        /// <item><description>0: Disabled. This is the default value.</description></item>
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
        /// <item><description><para>true: Enables domain-level authentication.</para>
        /// </description></item>
        /// <item><description><para>false: Disables domain-level authentication.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is used only for domain-level authentication. Ignore this parameter for sender address-level authentication.</para>
        /// <ol>
        /// <item><description><para>Create the address <a href="mailto:domain-auth-created-by-system@example.com">domain-auth-created-by-system@example.com</a> in the console. Keep the prefix before @ fixed and use your own domain name as the suffix.</para>
        /// </description></item>
        /// <item><description></description></item>
        /// </ol>
        /// <para><b>API scenario</b></para>
        /// <para>If AccountName is set to the domain name, the recipient sees <a href="mailto:domain-auth-created-by-system@example.com">domain-auth-created-by-system@example.com</a> as the sender.</para>
        /// <para>If AccountName is set to a custom sender address of the domain name, the recipient sees the custom sender address as the sender.</para>
        /// <para><b>SMTP scenario</b></para>
        /// <para>a. Call the ModifyPWByDomain operation to set the domain name password.</para>
        /// <para>b. Use the domain name and the set password for authentication. Pass a custom address, such as <a href="mailto:user@example.com">user@example.com</a>, as the actual sender in the mailfrom parameter. The recipient sees <a href="mailto:user@example.com">user@example.com</a> as the sender.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DomainAuth")]
        [Validation(Required=false)]
        public bool? DomainAuth { get; set; }

        /// <summary>
        /// <para>The email header settings.</para>
        /// <para>Both standard and non-standard fields must comply with the syntax requirements for headers in the standard. For API email sending, you can pass up to 10 headers through the headers field. Headers that exceed the limit are ignored. SMTP has no limit.</para>
        /// <ol>
        /// <item><description>Standard fields</description></item>
        /// </ol>
        /// <para>Message-ID, List-Unsubscribe, and List-Unsubscribe-Post.</para>
        /// <para>Standard fields overwrite the original values in the email header.</para>
        /// <ol start="2">
        /// <item><description>Non-standard fields</description></item>
        /// </ol>
        /// <para>Case-insensitive.</para>
        /// <para>a. Starts with X-User-: Not pushed to EventBridge (EB) or Message Service (MNS). This is required only for the API. SMTP allows any custom prefix.</para>
        /// <para>b. Starts with X-User-Notify-: Pushed to EB and MNS. Supported by both the API and SMTP.</para>
        /// <para>When pushed to EB or MNS, the header field includes these fields.</para>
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
        /// <para>The ID of the independent IP address pool. Users who have purchased independent IP addresses can use this parameter to specify the outbound IP address for this email sending.</para>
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
        /// <para>The recipient list. The number of recipients cannot exceed 100. This parameter and ReceiversName are mutually exclusive. If both Receivers and ReceiversName are specified, ReceiversName takes precedence. Example: [{&quot;To&quot;:[&quot;<a href="mailto:Jackie@example.com">Jackie@example.com</a>&quot;],&quot;TemplateData&quot;:{&quot;UserName&quot;:&quot;Jackie&quot;}},{&quot;To&quot;:[&quot;<a href="mailto:Tom@example.com">Tom@example.com</a>&quot;],&quot;TemplateData&quot;:{&quot;UserName&quot;:&quot;Tom&quot;}}]</para>
        /// </summary>
        [NameInMap("Receivers")]
        [Validation(Required=false)]
        public List<BatchSendMailRequestReceivers> Receivers { get; set; }
        public class BatchSendMailRequestReceivers : TeaModel {
            /// <summary>
            /// <para>The email template parameters, which are of the JSON map data type.</para>
            /// </summary>
            [NameInMap("TemplateData")]
            [Validation(Required=false)]
            public Dictionary<string, string> TemplateData { get; set; }

            /// <summary>
            /// <para>The recipient list, which is an array.</para>
            /// </summary>
            [NameInMap("To")]
            [Validation(Required=false)]
            public List<string> To { get; set; }

        }

        /// <summary>
        /// <para>The name of the pre-created recipient list to which recipients have been uploaded.</para>
        /// <para>Note:</para>
        /// <para>The number of recipients in the list must not exceed the remaining daily quota. Otherwise, the email sending fails.</para>
        /// <para>The recipient list must not be deleted for at least 10 minutes after the task is triggered. Otherwise, the email sending may fail.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test2</para>
        /// </summary>
        [NameInMap("ReceiversName")]
        [Validation(Required=false)]
        public string ReceiversName { get; set; }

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
        /// <para>Xiaohong</para>
        /// </summary>
        [NameInMap("ReplyAddressAlias")]
        [Validation(Required=false)]
        public string ReplyAddressAlias { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The name of the email tag.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test3</para>
        /// </summary>
        [NameInMap("TagName")]
        [Validation(Required=false)]
        public string TagName { get; set; }

        /// <summary>
        /// <para>The custom email content. You can directly specify the content to send without creating a template in advance. This parameter and TemplateName are mutually exclusive. If both TemplateContent and TemplateName are specified, TemplateName takes precedence.</para>
        /// </summary>
        [NameInMap("TemplateContent")]
        [Validation(Required=false)]
        public BatchSendMailRequestTemplateContent TemplateContent { get; set; }
        public class BatchSendMailRequestTemplateContent : TeaModel {
            /// <summary>
            /// <para>The display name of the sender.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Jackie</para>
            /// </summary>
            [NameInMap("Alias")]
            [Validation(Required=false)]
            public string Alias { get; set; }

            /// <summary>
            /// <para>The HTML body of the email. Note: HtmlBody and TextBody are for different types of email content. You must specify one of them. The new SDK limits the Body parameter to approximately 8 MB (Java 1.4.0 and later, Python 3 1.4.0 and later, PHP 1.4.0 and later).</para>
            /// 
            /// <b>Example:</b>
            /// <h1>10% off storewide, today only</h1>
            /// </summary>
            [NameInMap("HtmlBody")]
            [Validation(Required=false)]
            public string HtmlBody { get; set; }

            /// <summary>
            /// <para>The subject of the email.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Black Friday, exclusive discounts are here</para>
            /// </summary>
            [NameInMap("Subject")]
            [Validation(Required=false)]
            public string Subject { get; set; }

            /// <summary>
            /// <para>The text body of the email. Note: HtmlBody and TextBody are for different types of email content. You must specify one of them. The new SDK limits the Body parameter to approximately 8 MB (Java 1.4.0 and later, Python 3 1.4.0 and later, PHP 1.4.0 and later).</para>
            /// 
            /// <b>Example:</b>
            /// <para>10% off storewide, today only</para>
            /// </summary>
            [NameInMap("TextBody")]
            [Validation(Required=false)]
            public string TextBody { get; set; }

        }

        /// <summary>
        /// <para>The name of the pre-created and approved template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test1</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

        /// <summary>
        /// <para>The filtering level. For more information, see <a href="https://help.aliyun.com/document_detail/2689048.html">Unsubscribe link generation and filtering mechanism</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>disabled: Does not filter.</description></item>
        /// <item><description>default: Uses the default policy. Bulk addresses are filtered at the sender address level.</description></item>
        /// <item><description>mailfrom: Filtered at the sender address level.</description></item>
        /// <item><description>mailfrom_domain: Filtered at the sender domain name level.</description></item>
        /// <item><description>edm_id: Filtered at the account level.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>mailfrom_domain</para>
        /// </summary>
        [NameInMap("UnSubscribeFilterLevel")]
        [Validation(Required=false)]
        public string UnSubscribeFilterLevel { get; set; }

        /// <summary>
        /// <para>The type of the generated unsubscribe link. For more information, see <a href="https://help.aliyun.com/document_detail/2689048.html">Unsubscribe link generation and filtering mechanism</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>disabled: Does not generate an unsubscribe link.</description></item>
        /// <item><description>default: Uses the default policy. An unsubscribe link is generated when a bulk sender address sends emails to specific domain names, such as those containing the keywords &quot;gmail&quot;, &quot;yahoo&quot;, &quot;google&quot;, &quot;aol.com&quot;, &quot;hotmail&quot;, &quot;outlook&quot;, and &quot;ymail.com&quot;. The display language is automatically identified based on the recipient&quot;s browser settings.</description></item>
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
