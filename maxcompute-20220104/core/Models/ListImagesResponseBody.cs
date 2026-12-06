// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListImagesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of images and cursor pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListImagesResponseBodyData Data { get; set; }
        public class ListImagesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of images that meet the query conditions.</para>
            /// </summary>
            [NameInMap("dataList")]
            [Validation(Required=false)]
            public List<ListImagesResponseBodyDataDataList> DataList { get; set; }
            public class ListImagesResponseBodyDataDataList : TeaModel {
                /// <summary>
                /// <para>The image description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Python data processing environment</para>
                /// </summary>
                [NameInMap("comment")]
                [Validation(Required=false)]
                public string Comment { get; set; }

                /// <summary>
                /// <para>The creation time of the custom image. The value is a UNIX timestamp in seconds. This field is omitted for built-in images.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1795132800</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The label of the built-in image. This field is omitted for custom images.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Python</para>
                /// </summary>
                [NameInMap("label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The name of the image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_python_image</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The source address of the custom image in Container Registry. The address includes the namespace, repository, and version tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>registry.cn-hangzhou.aliyuncs.com/example_namespace/example_python:1.0</para>
                /// </summary>
                [NameInMap("repository")]
                [Validation(Required=false)]
                public string Repository { get; set; }

                /// <summary>
                /// <para>The size of the custom image. The value is a string that contains the numeric value and unit. This field is omitted for built-in images.</para>
                /// 
                /// <b>Example:</b>
                /// <para>256MB</para>
                /// </summary>
                [NameInMap("size")]
                [Validation(Required=false)]
                public string Size { get; set; }

                /// <summary>
                /// <para>The status of the custom image. Valid values: INITIALIZING (initializing), SUCCESS (normal), FAILED (failed), and DELETING (deleting). This field is omitted for built-in images.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUCCESS</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The version of the built-in image. For custom images, you can view the tag from the image source address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3.11</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

            /// <summary>
            /// <para>The pagination cursor for the next page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_next_marker</para>
            /// </summary>
            [NameInMap("marker")]
            [Validation(Required=false)]
            public string Marker { get; set; }

            /// <summary>
            /// <para>The maximum number of entries to return in this query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("maxItem")]
            [Validation(Required=false)]
            public int? MaxItem { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidArgument</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier for the API request. Provide this identifier when troubleshooting issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
