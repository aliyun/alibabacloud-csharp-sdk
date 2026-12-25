// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Csas20230120.Models
{
    public class ListPrivateAccessTagsResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>54C1D236-CDB9-586C-B44D-AFDCEA195545</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of private access tags.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<ListPrivateAccessTagsResponseBodyTags> Tags { get; set; }
        public class ListPrivateAccessTagsResponseBodyTags : TeaModel {
            /// <summary>
            /// <para>The IDs of the private access applications.</para>
            /// </summary>
            [NameInMap("ApplicationIds")]
            [Validation(Required=false)]
            public List<string> ApplicationIds { get; set; }

            /// <summary>
            /// <para>The time when the private access tag was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-10-10 11:39:34</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the private access tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a private access tag</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The list of download control policy IDs associated with the label.</para>
            /// </summary>
            [NameInMap("DownloadControlPolicyIds")]
            [Validation(Required=false)]
            public List<string> DownloadControlPolicyIds { get; set; }

            /// <summary>
            /// <para>The name of the private access tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tag_name</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The IDs of the private access policies.</para>
            /// </summary>
            [NameInMap("PolicyIds")]
            [Validation(Required=false)]
            public List<string> PolicyIds { get; set; }

            /// <summary>
            /// <para>The ID of the private access tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tag-d3f64e8bdd4a****</para>
            /// </summary>
            [NameInMap("TagId")]
            [Validation(Required=false)]
            public string TagId { get; set; }

            /// <summary>
            /// <para>The type of the private access tag. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Default</b>: Default.</description></item>
            /// <item><description><b>Custom</b>: Custom.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Default</para>
            /// </summary>
            [NameInMap("TagType")]
            [Validation(Required=false)]
            public string TagType { get; set; }

        }

        /// <summary>
        /// <para>The total number of private access tags.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalNum")]
        [Validation(Required=false)]
        public int? TotalNum { get; set; }

    }

}
