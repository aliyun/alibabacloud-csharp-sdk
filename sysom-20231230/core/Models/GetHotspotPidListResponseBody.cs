// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class GetHotspotPidListResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SysomOpenAPI.InvalidParameter</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetHotspotPidListResponseBodyData Data { get; set; }
        public class GetHotspotPidListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The name of the pod to query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sm-20--ee233716-be50-4fe5-83fb-b75ab0476105</para>
            /// </summary>
            [NameInMap("cgroup")]
            [Validation(Required=false)]
            public string Cgroup { get; set; }

            /// <summary>
            /// <para>The list of column names.</para>
            /// </summary>
            [NameInMap("columns")]
            [Validation(Required=false)]
            public List<string> Columns { get; set; }

            /// <summary>
            /// <para>The scope of the pod query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>all</para>
            /// </summary>
            [NameInMap("podScope")]
            [Validation(Required=false)]
            public string PodScope { get; set; }

            /// <summary>
            /// <para>The name of the table to query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prof_atp_java</para>
            /// </summary>
            [NameInMap("table")]
            [Validation(Required=false)]
            public string Table { get; set; }

            /// <summary>
            /// <para>The list of process information.</para>
            /// </summary>
            [NameInMap("values")]
            [Validation(Required=false)]
            public List<List<string>> Values { get; set; }

        }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>2D693121-C925-5154-8DF6-C09A8B369822</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
