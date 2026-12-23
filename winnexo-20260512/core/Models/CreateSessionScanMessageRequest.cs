// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class CreateSessionScanMessageRequest : TeaModel {
        /// <summary>
        /// <para>The platform application token issued by the console. If this parameter is passed, the operation is executed as the user specified by opsUserId or opsUserCode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn_app_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("appToken")]
        [Validation(Required=false)]
        public string AppToken { get; set; }

        /// <summary>
        /// <para>The ID of the turn from which the candidate originates when confirming a credit skill candidate. You must also pass the target skill code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gen-01</para>
        /// </summary>
        [NameInMap("confirmationTurnId")]
        [Validation(Required=false)]
        public string ConfirmationTurnId { get; set; }

        /// <summary>
        /// <para>The text content. This parameter cannot be empty and can contain up to 20,000 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Summarize the reasons by position</para>
        /// </summary>
        [NameInMap("content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The proxy user identifier, which corresponds to the identifier configured in the application credentials (winnexo_uid, source_uid, or user attribute code). Pass either this parameter or opsUserId. If both are passed, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The proxy user identifier, which corresponds to the identifier configured in the application credentials (winnexo_uid, source_uid, or user attribute code). Pass either this parameter or opsUserCode. If both are passed, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The IDs of accessible reference files. You can specify up to 20 IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;file-01&quot;]</para>
        /// </summary>
        [NameInMap("referenceFileIds")]
        [Validation(Required=false)]
        public List<string> ReferenceFileIds { get; set; }

        /// <summary>
        /// <para>The idempotency key for the same submission, which must be 1 to 128 characters in length. Use the original value for retries and a new value for new operations.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b67af4b4-23e9-4384-8bb1-1199fd2b67c4</para>
        /// </summary>
        [NameInMap("requestKey")]
        [Validation(Required=false)]
        public string RequestKey { get; set; }

        /// <summary>
        /// <para>The ordered text and skill reference segments. You can specify up to 100 segments.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;type&quot;:&quot;text&quot;,&quot;content&quot;:&quot;Summarize the reasons by position&quot;}]</para>
        /// </summary>
        [NameInMap("segments")]
        [Validation(Required=false)]
        public List<CreateSessionScanMessageRequestSegments> Segments { get; set; }
        public class CreateSessionScanMessageRequestSegments : TeaModel {
            /// <summary>
            /// <para>The text content. This parameter cannot be empty and can contain up to 20,000 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Summarize the reasons by position</para>
            /// </summary>
            [NameInMap("content")]
            [Validation(Required=false)]
            public string Content { get; set; }

            /// <summary>
            /// <para>The display name of the skill reference segment.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sales Report</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The unique code of the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales-report</para>
            /// </summary>
            [NameInMap("skillCode")]
            [Validation(Required=false)]
            public string SkillCode { get; set; }

            /// <summary>
            /// <para>The type of the reference segment. Valid values: text: text. skill: skill.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>text</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The codes of referenced skills. You can specify up to 20 codes, which must be consistent with the ordered reference segments.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sales-report&quot;]</para>
        /// </summary>
        [NameInMap("skillCodes")]
        [Validation(Required=false)]
        public List<string> SkillCodes { get; set; }

        /// <summary>
        /// <para>The code of the skill to be analyzed. This parameter can be specified only for credit analysis.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales-report</para>
        /// </summary>
        [NameInMap("targetSkillCode")]
        [Validation(Required=false)]
        public string TargetSkillCode { get; set; }

        /// <summary>
        /// <para>The execution ID of a scan, which is returned by the run operation or the execution record list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SCAN-20261214-0123456789ab</para>
        /// </summary>
        [NameInMap("taskKey")]
        [Validation(Required=false)]
        public string TaskKey { get; set; }

        /// <summary>
        /// <para>The tenant ID. This is a common parameter. If this parameter is not specified, the default tenant of the caller is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
