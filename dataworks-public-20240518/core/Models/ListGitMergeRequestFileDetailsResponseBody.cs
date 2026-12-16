// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListGitMergeRequestFileDetailsResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the source and target files. The order is the same as that of the input parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("FileDetails")]
        [Validation(Required=false)]
        public List<ListGitMergeRequestFileDetailsResponseBodyFileDetails> FileDetails { get; set; }
        public class ListGitMergeRequestFileDetailsResponseBodyFileDetails : TeaModel {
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
            /// <para>The UUID of the object. This value may be empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("ObjectId")]
            [Validation(Required=false)]
            public string ObjectId { get; set; }

            /// <summary>
            /// <para>The source file. This value is empty when the file is deleted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("SourceFile")]
            [Validation(Required=false)]
            public ListGitMergeRequestFileDetailsResponseBodyFileDetailsSourceFile SourceFile { get; set; }
            public class ListGitMergeRequestFileDetailsResponseBodyFileDetailsSourceFile : TeaModel {
                /// <summary>
                /// <para>The email address of the author.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("AuthorEmail")]
                [Validation(Required=false)]
                public string AuthorEmail { get; set; }

                /// <summary>
                /// <para>The name of the author.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("AuthorName")]
                [Validation(Required=false)]
                public string AuthorName { get; set; }

                /// <summary>
                /// <para>The ID of the last commit that modified the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("CommitId")]
                [Validation(Required=false)]
                public string CommitId { get; set; }

                /// <summary>
                /// <para>The commit message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("CommitMessage")]
                [Validation(Required=false)]
                public string CommitMessage { get; set; }

                /// <summary>
                /// <para>The commit time in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("CommittedTime")]
                [Validation(Required=false)]
                public long? CommittedTime { get; set; }

                /// <summary>
                /// <para>The script content. This value may be empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The path of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The FlowSpec JSON text.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Spec")]
                [Validation(Required=false)]
                public string Spec { get; set; }

            }

            /// <summary>
            /// <para>The target file. This value is empty when the file is newly added.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("TargetFile")]
            [Validation(Required=false)]
            public ListGitMergeRequestFileDetailsResponseBodyFileDetailsTargetFile TargetFile { get; set; }
            public class ListGitMergeRequestFileDetailsResponseBodyFileDetailsTargetFile : TeaModel {
                /// <summary>
                /// <para>The email address of the author.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("AuthorEmail")]
                [Validation(Required=false)]
                public string AuthorEmail { get; set; }

                /// <summary>
                /// <para>The name of the author.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("AuthorName")]
                [Validation(Required=false)]
                public string AuthorName { get; set; }

                /// <summary>
                /// <para>The ID of the last commit that modified the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("CommitId")]
                [Validation(Required=false)]
                public string CommitId { get; set; }

                /// <summary>
                /// <para>The commit message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("CommitMessage")]
                [Validation(Required=false)]
                public string CommitMessage { get; set; }

                /// <summary>
                /// <para>The commit time in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("CommittedTime")]
                [Validation(Required=false)]
                public long? CommittedTime { get; set; }

                /// <summary>
                /// <para>The script content. This value may be empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The path of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The FlowSpec JSON text.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Spec")]
                [Validation(Required=false)]
                public string Spec { get; set; }

            }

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
