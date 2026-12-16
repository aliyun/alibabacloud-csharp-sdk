// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListGitMergeRequestsResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("PagingInfo")]
        [Validation(Required=false)]
        public ListGitMergeRequestsResponseBodyPagingInfo PagingInfo { get; set; }
        public class ListGitMergeRequestsResponseBodyPagingInfo : TeaModel {
            /// <summary>
            /// <para>The resources on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("GitMergeRequests")]
            [Validation(Required=false)]
            public List<ListGitMergeRequestsResponseBodyPagingInfoGitMergeRequests> GitMergeRequests { get; set; }
            public class ListGitMergeRequestsResponseBodyPagingInfoGitMergeRequests : TeaModel {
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
                /// <para>The time when the merge request was created. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The creator of the merge request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Creator")]
                [Validation(Required=false)]
                public string Creator { get; set; }

                /// <summary>
                /// <para>The time when the merge execution ended. The value is a UNIX timestamp in milliseconds. This field is empty if the end time is not recorded.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1720000060000</para>
                /// </summary>
                [NameInMap("FinishTime")]
                [Validation(Required=false)]
                public long? FinishTime { get; set; }

                /// <summary>
                /// <para>The ID of the code repository configuration to which the merge request belongs.</para>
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
                /// <para>The source commit anchored for preview.</para>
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
                /// <para>The target commit anchored for preview.</para>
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
            /// <para>The page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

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
