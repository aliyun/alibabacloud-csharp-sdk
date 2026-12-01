// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListGovernObjectsResponseBody : TeaModel {
        /// <summary>
        /// <para>The backend response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The HTTP response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The details of the backend response exception.</para>
        /// 
        /// <b>Example:</b>
        /// <para>internal error</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The paged query result.</para>
        /// </summary>
        [NameInMap("PageResult")]
        [Validation(Required=false)]
        public ListGovernObjectsResponseBodyPageResult PageResult { get; set; }
        public class ListGovernObjectsResponseBodyPageResult : TeaModel {
            /// <summary>
            /// <para>The paged list of governance objects.</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<ListGovernObjectsResponseBodyPageResultData> Data { get; set; }
            public class ListGovernObjectsResponseBodyPageResultData : TeaModel {
                /// <summary>
                /// <para>The time when the report was submitted.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-31 10:10:59</para>
                /// </summary>
                [NameInMap("CommitTime")]
                [Validation(Required=false)]
                public string CommitTime { get; set; }

                /// <summary>
                /// <para>The ID of the governance object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>139487419630</para>
                /// </summary>
                [NameInMap("GovernItemId")]
                [Validation(Required=false)]
                public long? GovernItemId { get; set; }

                /// <summary>
                /// <para>The ID of the governance object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>-643545112181</para>
                /// </summary>
                [NameInMap("GovernObjectId")]
                [Validation(Required=false)]
                public long? GovernObjectId { get; set; }

                /// <summary>
                /// <para>Indicates whether rectification is in progress.</para>
                /// </summary>
                [NameInMap("IsRectify")]
                [Validation(Required=false)]
                public bool? IsRectify { get; set; }

                /// <summary>
                /// <para>The list of owners.</para>
                /// </summary>
                [NameInMap("Owners")]
                [Validation(Required=false)]
                public List<ListGovernObjectsResponseBodyPageResultDataOwners> Owners { get; set; }
                public class ListGovernObjectsResponseBodyPageResultDataOwners : TeaModel {
                    /// <summary>
                    /// <para>The display name of the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Yang Jing2088252351182803</para>
                    /// </summary>
                    [NameInMap("DisplayName")]
                    [Validation(Required=false)]
                    public string DisplayName { get; set; }

                    /// <summary>
                    /// <para>The ID of the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123456</para>
                    /// </summary>
                    [NameInMap("UserId")]
                    [Validation(Required=false)]
                    public string UserId { get; set; }

                }

                /// <summary>
                /// <para>The governance issue object.</para>
                /// </summary>
                [NameInMap("Problem")]
                [Validation(Required=false)]
                public ListGovernObjectsResponseBodyPageResultDataProblem Problem { get; set; }
                public class ListGovernObjectsResponseBodyPageResultDataProblem : TeaModel {
                    /// <summary>
                    /// <para>The ID of the object.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>9223058119411358258</para>
                    /// </summary>
                    [NameInMap("ObjectId")]
                    [Validation(Required=false)]
                    public string ObjectId { get; set; }

                    /// <summary>
                    /// <para>The ID of the parent object.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>913836</para>
                    /// </summary>
                    [NameInMap("ParentObjectId")]
                    [Validation(Required=false)]
                    public string ParentObjectId { get; set; }

                    /// <summary>
                    /// <para>The contact email for the governance issue.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="mailto:126983612986391@gamail.com">126983612986391@gamail.com</a></para>
                    /// </summary>
                    [NameInMap("ProblemContactMail")]
                    [Validation(Required=false)]
                    public string ProblemContactMail { get; set; }

                    /// <summary>
                    /// <para>The other contact information for the governance issue.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Li Si</para>
                    /// </summary>
                    [NameInMap("ProblemContactOther")]
                    [Validation(Required=false)]
                    public string ProblemContactOther { get; set; }

                    /// <summary>
                    /// <para>The contact phone number for the governance issue.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>16278902467</para>
                    /// </summary>
                    [NameInMap("ProblemContactPhone")]
                    [Validation(Required=false)]
                    public string ProblemContactPhone { get; set; }

                    /// <summary>
                    /// <para>The description of the governance issue.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Governance issue description</para>
                    /// </summary>
                    [NameInMap("ProblemDesc")]
                    [Validation(Required=false)]
                    public string ProblemDesc { get; set; }

                    /// <summary>
                    /// <para>The method used to submit the issue.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SYSTEM</para>
                    /// </summary>
                    [NameInMap("ProblemSubmitType")]
                    [Validation(Required=false)]
                    public string ProblemSubmitType { get; set; }

                    /// <summary>
                    /// <para>The user who submitted the issue.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123456</para>
                    /// </summary>
                    [NameInMap("ProblemSubmitter")]
                    [Validation(Required=false)]
                    public string ProblemSubmitter { get; set; }

                    /// <summary>
                    /// <para>The username of the user who submitted the issue.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Zhang San</para>
                    /// </summary>
                    [NameInMap("ProblemSubmitterUserName")]
                    [Validation(Required=false)]
                    public string ProblemSubmitterUserName { get; set; }

                    /// <summary>
                    /// <para>The type of the governance issue.</para>
                    /// </summary>
                    [NameInMap("ProblemTypes")]
                    [Validation(Required=false)]
                    public List<string> ProblemTypes { get; set; }

                }

                /// <summary>
                /// <para>The property values.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;status&quot;:&quot;NEW&quot;,&quot;govern_object_id&quot;:&quot;913836&quot;}</para>
                /// </summary>
                [NameInMap("Properties")]
                [Validation(Required=false)]
                public Dictionary<string, object> Properties { get; set; }

                /// <summary>
                /// <para>The ID of the rectification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>-787032739353</para>
                /// </summary>
                [NameInMap("RectifyId")]
                [Validation(Required=false)]
                public long? RectifyId { get; set; }

                /// <summary>
                /// <para>The name of the rectification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Test rectification</para>
                /// </summary>
                [NameInMap("RectifyName")]
                [Validation(Required=false)]
                public string RectifyName { get; set; }

                /// <summary>
                /// <para>The remediation status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NEW</para>
                /// </summary>
                [NameInMap("RectifyStatus")]
                [Validation(Required=false)]
                public string RectifyStatus { get; set; }

                /// <summary>
                /// <para>The related knowledge base.</para>
                /// </summary>
                [NameInMap("RelatedKnowledge")]
                [Validation(Required=false)]
                public List<ListGovernObjectsResponseBodyPageResultDataRelatedKnowledge> RelatedKnowledge { get; set; }
                public class ListGovernObjectsResponseBodyPageResultDataRelatedKnowledge : TeaModel {
                    /// <summary>
                    /// <para>The cause of the issue.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Host exception, instance migrated with data loss</para>
                    /// </summary>
                    [NameInMap("Cause")]
                    [Validation(Required=false)]
                    public string Cause { get; set; }

                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Store scheduled power-on and power-off business domain grayscale list\n</para>
                    /// </summary>
                    [NameInMap("Desc")]
                    [Validation(Required=false)]
                    public string Desc { get; set; }

                    /// <summary>
                    /// <para>The ID of the knowledge.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-341426256859</para>
                    /// </summary>
                    [NameInMap("KnowledgeId")]
                    [Validation(Required=false)]
                    public long? KnowledgeId { get; set; }

                    /// <summary>
                    /// <para>The owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-mnneiiwtemj-wjuggee</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The name of the owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>buc_459782</para>
                    /// </summary>
                    [NameInMap("OwnerName")]
                    [Validation(Required=false)]
                    public string OwnerName { get; set; }

                    /// <summary>
                    /// <para>The Solutions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;Type&quot;:&quot;text&quot;,&quot;Value&quot;:&quot;OSS public network access&quot;}</para>
                    /// </summary>
                    [NameInMap("Solution")]
                    [Validation(Required=false)]
                    public string Solution { get; set; }

                    /// <summary>
                    /// <para>The title.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Makassar International Eight Festival &amp; Forum (F8 Makassar)</para>
                    /// </summary>
                    [NameInMap("Title")]
                    [Validation(Required=false)]
                    public string Title { get; set; }

                }

                /// <summary>
                /// <para>The status of the governance object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Success</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The total number of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>68</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>82E78D6B-AA8F-1FEF-8AA3-5C9DA2A79140</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
