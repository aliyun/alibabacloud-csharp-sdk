// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetFunctionInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The metadata of the objective function.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetFunctionInfoResponseBodyData Data { get; set; }
        public class GetFunctionInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The class path that implements the function.</para>
            /// 
            /// <b>Example:</b>
            /// <para>com.example.udf.ExampleFunction</para>
            /// </summary>
            [NameInMap("class")]
            [Validation(Required=false)]
            public string Class { get; set; }

            /// <summary>
            /// <para>The creation time of the function. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1793520000000</para>
            /// </summary>
            [NameInMap("creationTime")]
            [Validation(Required=false)]
            public long? CreationTime { get; set; }

            /// <summary>
            /// <para>The display name that consists of the project, schema, and function name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EXAMPLE_PROJECT.EXAMPLE_SCHEMA.example_function</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The function name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_function</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The account identifier of the object owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The list of full names of resources referenced by the function, returned as strings.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[example_project.example_schema.example.jar]</para>
            /// </summary>
            [NameInMap("resources")]
            [Validation(Required=false)]
            public string Resources { get; set; }

            /// <summary>
            /// <para>The name of the target schema.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_schema</para>
            /// </summary>
            [NameInMap("schema")]
            [Validation(Required=false)]
            public string Schema { get; set; }

        }

        /// <summary>
        /// <para>The request ID of the call. You can use this ID to query request logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
