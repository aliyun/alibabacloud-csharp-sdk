// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetGitMergeRequestResponseBody : TeaModel {
        /// <summary>
        /// <para>The resource details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("GitMergeRequest")]
        [Validation(Required=false)]
        public GetGitMergeRequestResponseBodyGitMergeRequest GitMergeRequest { get; set; }
        public class GetGitMergeRequestResponseBodyGitMergeRequest : TeaModel {
            /// <summary>
            /// <para>The list of conflicting objects.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;daily_orders:a4df0dcc&quot;]</para>
            /// </summary>
            [NameInMap("Conflicts")]
            [Validation(Required=false)]
            public List<string> Conflicts { get; set; }

            /// <summary>
            /// <para>The creation time in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The creator.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("Creator")]
            [Validation(Required=false)]
            public string Creator { get; set; }

            /// <summary>
            /// <para>The time when the merge execution ends, represented as a UNIX timestamp in milliseconds. This field is empty if the end time has not been recorded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1720000060000</para>
            /// </summary>
            [NameInMap("FinishTime")]
            [Validation(Required=false)]
            public long? FinishTime { get; set; }

            /// <summary>
            /// <para>The configuration ID of the associated Git repository.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("GitRepositoryId")]
            [Validation(Required=false)]
            public string GitRepositoryId { get; set; }

            /// <summary>
            /// <para>The merge request ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The reason for the failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The workspace ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

            /// <summary>
            /// <para>The source commit ID used for preview anchoring.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("SourceBranchCommitId")]
            [Validation(Required=false)]
            public string SourceBranchCommitId { get; set; }

            /// <summary>
            /// <para>The name of the source branch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("SourceBranchName")]
            [Validation(Required=false)]
            public string SourceBranchName { get; set; }

            /// <summary>
            /// <para>The status of the merge request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The target commit ID used for preview anchoring.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("TargetBranchCommitId")]
            [Validation(Required=false)]
            public string TargetBranchCommitId { get; set; }

            /// <summary>
            /// <para>The target branch name saved by the system.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("TargetBranchName")]
            [Validation(Required=false)]
            public string TargetBranchName { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>request-id</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
