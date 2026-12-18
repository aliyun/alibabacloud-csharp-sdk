// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ListPluginRepositoriesResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code. The value Ok is returned if the request succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of Codeup organizations and repositories.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListPluginRepositoriesResponseBodyData> Data { get; set; }
        public class ListPluginRepositoriesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The Codeup organization ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>664f1e2xxxx</para>
            /// </summary>
            [NameInMap("organizationId")]
            [Validation(Required=false)]
            public string OrganizationId { get; set; }

            /// <summary>
            /// <para>The Codeup organization name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-org</para>
            /// </summary>
            [NameInMap("organizationName")]
            [Validation(Required=false)]
            public string OrganizationName { get; set; }

            /// <summary>
            /// <para>The repositories under the organization.</para>
            /// </summary>
            [NameInMap("repositories")]
            [Validation(Required=false)]
            public List<ListPluginRepositoriesResponseBodyDataRepositories> Repositories { get; set; }
            public class ListPluginRepositoriesResponseBodyDataRepositories : TeaModel {
                /// <summary>
                /// <para>The Codeup repository ID, represented as a numeric string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678</para>
                /// </summary>
                [NameInMap("repositoryId")]
                [Validation(Required=false)]
                public string RepositoryId { get; set; }

                /// <summary>
                /// <para>The Codeup repository name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>my-custom-plugin</para>
                /// </summary>
                [NameInMap("repositoryName")]
                [Validation(Required=false)]
                public string RepositoryName { get; set; }

            }

        }

        /// <summary>
        /// <para>The response message that describes the result of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID used to track this API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FCA83-0416-588D-9763-2474980495F1</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
