// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListPipelineVersionsResponseBody : TeaModel {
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
        /// <para>The list of submitted versions.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListPipelineVersionsResponseBodyData Data { get; set; }
        public class ListPipelineVersionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Returns up to 100 recent submit records in descending order of Version, excluding unsubmitted drafts. The first record is the latest submission, which may not be published in dual-environment projects.</para>
            /// </summary>
            [NameInMap("Versions")]
            [Validation(Required=false)]
            public List<ListPipelineVersionsResponseBodyDataVersions> Versions { get; set; }
            public class ListPipelineVersionsResponseBodyDataVersions : TeaModel {
                /// <summary>
                /// <para>The submission comment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Adjust the daily scheduling time to 04:00</para>
                /// </summary>
                [NameInMap("Comment")]
                [Validation(Required=false)]
                public string Comment { get; set; }

                /// <summary>
                /// <para>Specifies whether the version is published. Valid values: true: Published. false: Not published.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Published")]
                [Validation(Required=false)]
                public bool? Published { get; set; }

                /// <summary>
                /// <para>The submission time. It is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1767225600000</para>
                /// </summary>
                [NameInMap("SubmitTime")]
                [Validation(Required=false)]
                public long? SubmitTime { get; set; }

                /// <summary>
                /// <para>The display name of the submitter. Do not use this field if the user ID is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhang San</para>
                /// </summary>
                [NameInMap("Submitter")]
                [Validation(Required=false)]
                public string Submitter { get; set; }

                /// <summary>
                /// <para>The submitted version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public int? Version { get; set; }

            }

        }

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
