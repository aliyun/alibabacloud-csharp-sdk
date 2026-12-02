// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class GetSmsSignResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the app ICP filing entity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000009***123</para>
        /// </summary>
        [NameInMap("AppIcpRecordId")]
        [Validation(Required=false)]
        public long? AppIcpRecordId { get; set; }

        /// <summary>
        /// <para>The common scenarios content.</para>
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
        public GetSmsSignResponseBodyAuditInfo AuditInfo { get; set; }
        public class GetSmsSignResponseBodyAuditInfo : TeaModel {
            /// <summary>
            /// <para>The review time. The format is yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-03 12:02:34</para>
            /// </summary>
            [NameInMap("AuditDate")]
            [Validation(Required=false)]
            public string AuditDate { get; set; }

            /// <summary>
            /// <para>The reason for rejection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The qualification information is insufficient to determine whether this signature can be applied for</para>
            /// </summary>
            [NameInMap("RejectInfo")]
            [Validation(Required=false)]
            public string RejectInfo { get; set; }

        }

        /// <summary>
        /// <para>The review status of the letter of authorization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Approved.</description></item>
        /// <item><description>false: Rejected. This includes all statuses other than approved.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AuthorizationLetterAuditPass")]
        [Validation(Required=false)]
        public bool? AuthorizationLetterAuditPass { get; set; }

        /// <summary>
        /// <para>The ID of the letter of authorization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000********1234</para>
        /// </summary>
        [NameInMap("AuthorizationLetterId")]
        [Validation(Required=false)]
        public long? AuthorizationLetterId { get; set; }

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
        /// <para>The date and time when the text message signature was created. The format is yyyy-MM-dd HH:mm:ss.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-06-03 10:02:34</para>
        /// </summary>
        [NameInMap("CreateDate")]
        [Validation(Required=false)]
        public string CreateDate { get; set; }

        /// <summary>
        /// <para>The list of supplementary files, such as uploaded business proof files or business screenshot files.</para>
        /// </summary>
        [NameInMap("FileUrlList")]
        [Validation(Required=false)]
        public List<string> FileUrlList { get; set; }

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
        /// <para>The ticket ID.</para>
        /// <para>Reviewers use this parameter when querying the review. You must provide this ticket ID when you request an expedited review.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20044156924</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public string OrderId { get; set; }

        /// <summary>
        /// <para>The qualification ID. This is the ID of the qualification associated with the signature application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2004393****</para>
        /// </summary>
        [NameInMap("QualificationId")]
        [Validation(Required=false)]
        public long? QualificationId { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> Use <c>SignIspRegisterDetailList</c> to view the real-name registration results of each carrier.</para>
        /// <para>The real-name registration result of the signature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Registration failed.</description></item>
        /// <item><description>1: Registration successful.</description></item>
        /// <item><description>2: Registration expired.</description></item>
        /// <item><description>-1: No status.</description></item>
        /// </list>
        /// <para>For more information about the real-name registration of signatures and recommended operations, see <a href="https://help.aliyun.com/document_detail/2873145.html">Real-name registration of signatures and recommended operations</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RegisterResult")]
        [Validation(Required=false)]
        public int? RegisterResult { get; set; }

        /// <summary>
        /// <para>The scenario description of the text message signature. The description cannot exceed 200 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Verification code for logon scenarios</para>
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

        /// <summary>
        /// <para>The code of the text message signature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SIGN_100000077042023_17174665*****_ZM2kG</para>
        /// </summary>
        [NameInMap("SignCode")]
        [Validation(Required=false)]
        public string SignCode { get; set; }

        /// <summary>
        /// <para>The list of carrier registration statuses. To obtain the data returned for this parameter, you must <a href="https://api.aliyun.com/api-tools/sdk/Dysmsapi?version=2017-05-25&language=java-tea&tab=primer-doc">update the SDK</a> to version 4.1.2 or later.</para>
        /// </summary>
        [NameInMap("SignIspRegisterDetailList")]
        [Validation(Required=false)]
        public List<GetSmsSignResponseBodySignIspRegisterDetailList> SignIspRegisterDetailList { get; set; }
        public class GetSmsSignResponseBodySignIspRegisterDetailList : TeaModel {
            /// <summary>
            /// <para>The carrier type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>mobile</b>: China Mobile.</description></item>
            /// <item><description><b>unicom</b>: China Unicom.</description></item>
            /// <item><description><b>telecom</b>: China Telecom.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>telecom</para>
            /// </summary>
            [NameInMap("OperatorCode")]
            [Validation(Required=false)]
            public string OperatorCode { get; set; }

            /// <summary>
            /// <para>The time when the carrier provided feedback. The format is yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-06-13 15:55:26</para>
            /// </summary>
            [NameInMap("OperatorCompleteTime")]
            [Validation(Required=false)]
            public string OperatorCompleteTime { get; set; }

            /// <summary>
            /// <para>The registration status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Registration failed. The reason may be that the qualification information is inconsistent with the MIIT registration information, or the carrier does not support the registration. Log on to the <a href="https://dysms.console.aliyun.com/domestic/text/sign">Short Message Service console</a> to view the specific reason and perform operations as prompted.</description></item>
            /// <item><description><b>1</b>: Registered and pending verification. At least one sub-port carrier has returned a successful registration result. Send verification codes or notification messages to mobile phone numbers of different carriers in small batches and multiple times for verification.</description></item>
            /// <item><description><b>2</b>: Registration expired. The registration result expires if the signature has no sending records for more than 6 months. To reuse the signature, initiate a new registration in the <a href="https://dysms.console.aliyun.com/domestic/text/sign">Short Message Service console</a>.</description></item>
            /// <item><description><b>3</b>: Registration successful. At least one sub-port carrier has returned a successful registration result, and the verified message delivery success rate meets expectations. Continue to monitor the delivery success rate.</description></item>
            /// <item><description><b>-1</b>: Registering. No registration result has been received from the carrier. Wait until the signature registration status changes to Registered and pending verification before sending messages in batches. You can try sending messages by using this signature in small batches and multiple times to observe the delivery effect.</description></item>
            /// <item><description><b>-2</b>: Not registered. The reason may be that the signature is not associated with a real-name qualification or the associated qualification information is incomplete. Modify the current qualification or edit the signature to bind another qualification, and then initiate a new registration.</description></item>
            /// </list>
            /// <para>For more information about the real-name registration of signatures and recommended operations, see <a href="https://help.aliyun.com/document_detail/2873145.html">Real-name registration of signatures and recommended operations</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("RegisterStatus")]
            [Validation(Required=false)]
            public int? RegisterStatus { get; set; }

            /// <summary>
            /// <para>The list of reasons for the registration status.</para>
            /// </summary>
            [NameInMap("RegisterStatusReasons")]
            [Validation(Required=false)]
            public List<GetSmsSignResponseBodySignIspRegisterDetailListRegisterStatusReasons> RegisterStatusReasons { get; set; }
            public class GetSmsSignResponseBodySignIspRegisterDetailListRegisterStatusReasons : TeaModel {
                /// <summary>
                /// <para>The reason code for the registration status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>UNBINDING_QUA</b>: The signature is not associated with a qualification.</description></item>
                /// <item><description><b>BINDING_INCOMPLETE_QUA</b>: The associated qualification information is incomplete.</description></item>
                /// <item><description><b>NON_REGISTER</b>: No registration is initiated.</description></item>
                /// <item><description><b>REGISTERING</b>: The signature is being registered.</description></item>
                /// <item><description><b>DETECTING</b>: No detection is initiated or detection is in progress.</description></item>
                /// <item><description><b>DETECT_SUCCESS</b>: Registration successful.</description></item>
                /// <item><description><b>QUALIFICATION_ERROR</b>: Qualification error.</description></item>
                /// <item><description><b>SIGNATURE_ERROR</b>: Signature error.</description></item>
                /// <item><description><b>SIGNATURE_QUALIFICATION_ERROR</b>: The signature does not match the qualification.</description></item>
                /// <item><description><b>ONE_CODE_MULTIPLE_SIGN</b>: Extension code error.</description></item>
                /// <item><description><b>OTHERS_ERROR</b>: Other errors.</description></item>
                /// <item><description><b>REGISTER_TIMEOUT</b>: Registration timed out.</description></item>
                /// <item><description><b>NO_SEND_RECORD</b>: The signature has no sending records for more than 6 months.</description></item>
                /// <item><description><b>EXT_CODE_RECYCLE</b>: The extension code is reclaimed.</description></item>
                /// <item><description><b>SUBPORT_RECYCLE</b>: The sub-port is regulated by the carrier.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>REGISTER_TIMEOUT</para>
                /// </summary>
                [NameInMap("ReasonCode")]
                [Validation(Required=false)]
                public string ReasonCode { get; set; }

                /// <summary>
                /// <para>The list of reason descriptions. Zero or more reason descriptions may be returned. A reason code does not necessarily have a corresponding reason description.</para>
                /// </summary>
                [NameInMap("ReasonDescList")]
                [Validation(Required=false)]
                public List<string> ReasonDescList { get; set; }

            }

        }

        /// <summary>
        /// <para>The name of the text message signature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Logon verification</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The review status of the signature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Under review.</description></item>
        /// <item><description><b>1</b>: Approved.</description></item>
        /// <item><description><b>2</b>: Rejected. Check the <c>AuditInfo.RejectInfo</c> response parameter for the reason.</description></item>
        /// <item><description><b>10</b>: Review canceled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("SignStatus")]
        [Validation(Required=false)]
        public long? SignStatus { get; set; }

        /// <summary>
        /// <para>The signature tag. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>2: Custom signature created by the user.</description></item>
        /// <item><description>3: Signature provided by the system.</description></item>
        /// <item><description>4: Test signature.</description></item>
        /// <item><description>5: Trial signature.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("SignTag")]
        [Validation(Required=false)]
        public string SignTag { get; set; }

        /// <summary>
        /// <para>The scenarios of the signature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Registered trademark name</para>
        /// </summary>
        [NameInMap("SignUsage")]
        [Validation(Required=false)]
        public string SignUsage { get; set; }

        /// <summary>
        /// <para>Specifies whether the signature is used by the applicant or a third party.</para>
        /// <list type="bullet">
        /// <item><description><para>false: Used by the applicant. This is the default value.</para>
        /// </description></item>
        /// <item><description><para>true: Used by a third party.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ThirdParty")]
        [Validation(Required=false)]
        public bool? ThirdParty { get; set; }

        /// <summary>
        /// <para>The ID of the trademark entity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000009081***</para>
        /// </summary>
        [NameInMap("TrademarkId")]
        [Validation(Required=false)]
        public long? TrademarkId { get; set; }

    }

}
