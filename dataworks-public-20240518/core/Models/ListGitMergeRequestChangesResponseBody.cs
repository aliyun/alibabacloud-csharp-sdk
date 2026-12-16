// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListGitMergeRequestChangesResponseBody : TeaModel {
        /// <summary>
        /// <para>The paging information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("PagingInfo")]
        [Validation(Required=false)]
        public ListGitMergeRequestChangesResponseBodyPagingInfo PagingInfo { get; set; }
        public class ListGitMergeRequestChangesResponseBodyPagingInfo : TeaModel {
            /// <summary>
            /// <para>The list of resources on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("Changes")]
            [Validation(Required=false)]
            public List<ListGitMergeRequestChangesResponseBodyPagingInfoChanges> Changes { get; set; }
            public class ListGitMergeRequestChangesResponseBodyPagingInfoChanges : TeaModel {
                /// <summary>
                /// <para>The node command.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Command")]
                [Validation(Required=false)]
                public string Command { get; set; }

                /// <summary>
                /// <para>The logical identifier of the object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("LogicalName")]
                [Validation(Required=false)]
                public string LogicalName { get; set; }

                /// <summary>
                /// <para>The object name after the change.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The UUID of the object. This parameter may be empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("ObjectId")]
                [Validation(Required=false)]
                public string ObjectId { get; set; }

                /// <summary>
                /// <para>The operation type. Valid values: Add, Modify, Delete, and Rename.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("OpType")]
                [Validation(Required=false)]
                public string OpType { get; set; }

                /// <summary>
                /// <para>The original object name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("OriginalName")]
                [Validation(Required=false)]
                public string OriginalName { get; set; }

                /// <summary>
                /// <para>The original path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("OriginalPath")]
                [Validation(Required=false)]
                public string OriginalPath { get; set; }

                /// <summary>
                /// <para>The path after the change.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The root directory of the scenario to which the object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("RootDirectory")]
                [Validation(Required=false)]
                public string RootDirectory { get; set; }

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
