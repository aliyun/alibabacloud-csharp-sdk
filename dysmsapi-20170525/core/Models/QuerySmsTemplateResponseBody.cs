// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QuerySmsTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The request status code.</para>
        /// <list type="bullet">
        /// <item><description>A value of OK indicates that the request is successful.</description></item>
        /// <item><description>For other error codes, see <a href="https://help.aliyun.com/document_detail/101346.html">Error codes</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The time when the SMS template was created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-06-03 10:02:34</para>
        /// </summary>
        [NameInMap("CreateDate")]
        [Validation(Required=false)]
        public string CreateDate { get; set; }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The template review remark.</para>
        /// <list type="bullet">
        /// <item><description>If the review status is <b>Approved</b> or <b>Under review</b>, Reason returns &quot;No review remark&quot;.</description></item>
        /// <item><description>If the review status is <b>Rejected</b>, Reason returns the specific cause of the rejection.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>No review remark</para>
        /// </summary>
        [NameInMap("Reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A974B78-02BF-4C79-ADF3-90CFBA1B55B1</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The SMS template code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMS_1525****</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

        /// <summary>
        /// <para>The SMS template content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Dear member! Alibaba Cloud SMS wishes you a Happy New Year!</para>
        /// </summary>
        [NameInMap("TemplateContent")]
        [Validation(Required=false)]
        public string TemplateContent { get; set; }

        /// <summary>
        /// <para>The SMS template name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMS notification</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

        /// <summary>
        /// <para>The template review status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Under review.</description></item>
        /// <item><description><b>1</b>: Approved.</description></item>
        /// <item><description><b>2</b>: Rejected. The cause of the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/419287.html">ModifySmsTemplate</a> API operation, or modify the SMS template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description><b>10</b>: Review canceled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("TemplateStatus")]
        [Validation(Required=false)]
        public int? TemplateStatus { get; set; }

        /// <summary>
        /// <para>The SMS type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Verification code.</description></item>
        /// <item><description><b>1</b>: SMS notification.</description></item>
        /// <item><description><b>2</b>: Promotional message.</description></item>
        /// <item><description><b>3</b>: International and Hong Kong, Macao, and Taiwan message.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TemplateType")]
        [Validation(Required=false)]
        public int? TemplateType { get; set; }

    }

}
