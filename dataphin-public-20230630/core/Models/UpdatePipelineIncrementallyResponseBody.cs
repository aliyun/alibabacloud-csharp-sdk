// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdatePipelineIncrementallyResponseBody : TeaModel {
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
        /// <para>The pipeline update result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public UpdatePipelineIncrementallyResponseBodyData Data { get; set; }
        public class UpdatePipelineIncrementallyResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The server host information that processes the current request. This parameter may not be returned when you only move the directory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>worker-01 (192.0.2.10)</para>
            /// </summary>
            [NameInMap("HostMachine")]
            [Validation(Required=false)]
            public string HostMachine { get; set; }

            /// <summary>
            /// <para>The scheduling node ID corresponding to the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>n_12345</para>
            /// </summary>
            [NameInMap("NodeId")]
            [Validation(Required=false)]
            public string NodeId { get; set; }

            /// <summary>
            /// <para>The pipeline ID of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public long? PipelineId { get; set; }

            /// <summary>
            /// <para>The ID of the submission record to be published. This parameter is returned when a dual-environment project is successfully submitted and the submission details are obtained. This parameter is not returned when you only save the draft, only move the directory, or submit a BASIC project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>34567</para>
            /// </summary>
            [NameInMap("SubmitId")]
            [Validation(Required=false)]
            public long? SubmitId { get; set; }

            /// <summary>
            /// <para>The version number in the submission details, which is of the string type. This parameter is not returned when you only save the draft, only move the directory, or submit a BASIC project. If you need an integer version number for comparison, you can call ListPipelineVersions to obtain it.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid parameter</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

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
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
