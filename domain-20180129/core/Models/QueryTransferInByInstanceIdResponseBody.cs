// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class QueryTransferInByInstanceIdResponseBody : TeaModel {
        /// <summary>
        /// <para>The domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The email address to which the domain name transfer-in confirmation email is sent.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:username@example.com">username@example.com</a></para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>The time when the domain name transfer-in expires. The time format varies based on the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss, and the default time zone of the service runtime is used. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2018-03-28 00:41:42</para>
        /// </summary>
        [NameInMap("ExpirationDate")]
        [Validation(Required=false)]
        public string ExpirationDate { get; set; }

        /// <summary>
        /// <para>The timestamp when the transfer-in expires.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1514428524669</para>
        /// </summary>
        [NameInMap("ExpirationDateLong")]
        [Validation(Required=false)]
        public long? ExpirationDateLong { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>S20181T0WLI85212</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The time when the transfer-in information was updated. The time format varies based on the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss, and the default time zone of the service runtime is used. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2018-03-28 00:41:42</para>
        /// </summary>
        [NameInMap("ModificationDate")]
        [Validation(Required=false)]
        public string ModificationDate { get; set; }

        /// <summary>
        /// <para>The timestamp when the transfer-in information was updated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1514428524669</para>
        /// </summary>
        [NameInMap("ModificationDateLong")]
        [Validation(Required=false)]
        public long? ModificationDateLong { get; set; }

        /// <summary>
        /// <para>Specifies whether email verification is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NeedMailCheck")]
        [Validation(Required=false)]
        public bool? NeedMailCheck { get; set; }

        /// <summary>
        /// <para>The type of the progress bar for the transfer process. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Both email verification and naming review are required.</description></item>
        /// <item><description><b>1</b>: Email verification is required, but naming review is not required.</description></item>
        /// <item><description><b>2</b>: Naming review is required, but email verification is not required.</description></item>
        /// <item><description><b>3</b>: Neither email verification nor naming review is required.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ProgressBarType")]
        [Validation(Required=false)]
        public int? ProgressBarType { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AF7D4DCE-0776-47F2-A9B2-6FB85A87AA60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The error code for the failure cause when the transfer fails. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>clientCancelled</b>: You canceled the domain name transfer-in.</description></item>
        /// <item><description><b>clientRejected</b>: The original domain name registrar rejected the domain name transfer-in, or you rejected the transfer-in through the original registrar.</description></item>
        /// <item><description><b>serverCancelled</b>: The registry canceled the transfer-in.</description></item>
        /// <item><description><b>transferProhibited</b>: The domain name is in the transfer-prohibited status.</description></item>
        /// <item><description><b>transferExpired</b>: You did not complete the transfer-in confirmation within the validity period.</description></item>
        /// <item><description><b>nameVerificationFailed</b>: The domain name failed the naming review.</description></item>
        /// <item><description><b>transferSubmitted</b>: Another user has already submitted a transfer-in request for the domain name.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>clientCancelled</para>
        /// </summary>
        [NameInMap("ResultCode")]
        [Validation(Required=false)]
        public string ResultCode { get; set; }

        /// <summary>
        /// <para>The time when the transfer succeeded or failed. The time format varies based on the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss, and the default time zone of the service runtime is used. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2018-03-28 00:41:42</para>
        /// </summary>
        [NameInMap("ResultDate")]
        [Validation(Required=false)]
        public string ResultDate { get; set; }

        /// <summary>
        /// <para>The timestamp when the transfer succeeded or failed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1514428524669</para>
        /// </summary>
        [NameInMap("ResultDateLong")]
        [Validation(Required=false)]
        public long? ResultDateLong { get; set; }

        /// <summary>
        /// <para>The description of the failure cause when the transfer fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You canceled this domain name transfer-in</para>
        /// </summary>
        [NameInMap("ResultMsg")]
        [Validation(Required=false)]
        public string ResultMsg { get; set; }

        /// <summary>
        /// <para>The transfer status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>INIT</b>: The transfer-in is submitted.</description></item>
        /// <item><description><b>AUTHORIZATION</b>: The transfer-in is authorized (email verification).</description></item>
        /// <item><description><b>NAME_VERIFICATION</b>: The naming review is in progress.</description></item>
        /// <item><description><b>PASSWORD_VERIFICATION</b>: The transfer authorization code is being verified.</description></item>
        /// <item><description><b>PENDING</b>: The transfer-in is being processed.</description></item>
        /// <item><description><b>SUCCESS</b>: The transfer-in succeeds.</description></item>
        /// <item><description><b>FAIL</b>: The transfer-in fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("SimpleTransferInStatus")]
        [Validation(Required=false)]
        public string SimpleTransferInStatus { get; set; }

        /// <summary>
        /// <para>The detailed status of the domain name transfer-in. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>10</b>: Initial status.</description></item>
        /// <item><description><b>11</b>: The email verification token link is sent.</description></item>
        /// <item><description><b>19</b>: The token link is verified.</description></item>
        /// <item><description><b>20</b>: The naming review is submitted.</description></item>
        /// <item><description><b>21</b>: The naming review fails.</description></item>
        /// <item><description><b>29</b>: The naming review succeeds.</description></item>
        /// <item><description><b>31</b>: The transfer authorization code is incorrect.</description></item>
        /// <item><description><b>39</b>: The transfer-in is successfully submitted.</description></item>
        /// <item><description><b>50</b>: The customer cancels the transfer-in.</description></item>
        /// <item><description><b>51</b>: The transfer-in fails.</description></item>
        /// <item><description><b>52</b>: The transfer-in expires.</description></item>
        /// <item><description><b>59</b>: The transfer-in succeeds.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>11</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>The time when the transfer request was submitted. The time format varies based on the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss, and the default time zone of the service runtime is used. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2018-03-28 00:41:42</para>
        /// </summary>
        [NameInMap("SubmissionDate")]
        [Validation(Required=false)]
        public string SubmissionDate { get; set; }

        /// <summary>
        /// <para>The timestamp when the transfer request was submitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1514428524669</para>
        /// </summary>
        [NameInMap("SubmissionDateLong")]
        [Validation(Required=false)]
        public long? SubmissionDateLong { get; set; }

        /// <summary>
        /// <para>The time when the transfer authorization code was successfully submitted. The time format varies based on the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss, and the default time zone of the service runtime is used. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2018-03-28 00:41:42</para>
        /// </summary>
        [NameInMap("TransferAuthorizationCodeSubmissionDate")]
        [Validation(Required=false)]
        public string TransferAuthorizationCodeSubmissionDate { get; set; }

        /// <summary>
        /// <para>The timestamp when the transfer authorization code was successfully submitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1514428524669</para>
        /// </summary>
        [NameInMap("TransferAuthorizationCodeSubmissionDateLong")]
        [Validation(Required=false)]
        public long? TransferAuthorizationCodeSubmissionDateLong { get; set; }

        /// <summary>
        /// <para>The user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>Specifies whether the email address of the domain name registrant is obtained through WHOIS lookup. If the domain name transfer-in is in the authorization (email verification) stage and this field is set to <b>false</b>, the email address of the domain name registrant is not obtained through WHOIS lookup, and manual processing is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("WhoisMailStatus")]
        [Validation(Required=false)]
        public bool? WhoisMailStatus { get; set; }

    }

}
