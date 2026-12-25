// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpDetectOssObjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The cause returned when the identification task fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The file scan timed out. Please submit a new scan.</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use the ID to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The single-file identification results. This parameter is returned only when State is SUCCESS.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public SddpDetectOssObjectResponseBodyResult Result { get; set; }
        public class SddpDetectOssObjectResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The name of the OSS bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-archive</para>
            /// </summary>
            [NameInMap("BucketName")]
            [Validation(Required=false)]
            public string BucketName { get; set; }

            /// <summary>
            /// <para>The file format ID determined by the identification engine.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public long? Category { get; set; }

            /// <summary>
            /// <para>The file category code. You can call SddpListFileCategories to obtain this code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("FileCategoryCode")]
            [Validation(Required=false)]
            public long? FileCategoryCode { get; set; }

            /// <summary>
            /// <para>The MD5 digest of the object content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>57a449cbbe0cdd5ce7ef446aa96fbda1</para>
            /// </summary>
            [NameInMap("FileMd5")]
            [Validation(Required=false)]
            public string FileMd5 { get; set; }

            /// <summary>
            /// <para>Specifies whether sensitive data is identified. A value of true indicates that sensitive data is identified.</para>
            /// </summary>
            [NameInMap("IsSensitive")]
            [Validation(Required=false)]
            public bool? IsSensitive { get; set; }

            /// <summary>
            /// <para>The MIME type of the object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>application/pdf</para>
            /// </summary>
            [NameInMap("MimeType")]
            [Validation(Required=false)]
            public string MimeType { get; set; }

            /// <summary>
            /// <para>The full name of the object, including the directory prefix. The object key is case-sensitive.</para>
            /// 
            /// <b>Example:</b>
            /// <para>reports/2026/summary.pdf</para>
            /// </summary>
            [NameInMap("ObjectKey")]
            [Validation(Required=false)]
            public string ObjectKey { get; set; }

            /// <summary>
            /// <para>The risk level ID. ID <c>1</c> corresponds to <c>S0</c>, and IDs <c>2</c> to <c>11</c> correspond to <c>S1</c> to <c>S10</c> in sequence. A larger number indicates a higher risk level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("RiskLevelId")]
            [Validation(Required=false)]
            public long? RiskLevelId { get; set; }

            /// <summary>
            /// <para>The number of identification rules hit by the object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("RuleCount")]
            [Validation(Required=false)]
            public int? RuleCount { get; set; }

            /// <summary>
            /// <para>The number of sensitive data entries hit in the object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("SensitiveCount")]
            [Validation(Required=false)]
            public int? SensitiveCount { get; set; }

            /// <summary>
            /// <para>The hit sensitive data entries, including the identification rules and hit information.</para>
            /// </summary>
            [NameInMap("SensitiveData")]
            [Validation(Required=false)]
            public List<SddpDetectOssObjectResponseBodyResultSensitiveData> SensitiveData { get; set; }
            public class SddpDetectOssObjectResponseBodyResultSensitiveData : TeaModel {
                /// <summary>
                /// <para>The data category of the hit entry.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Email</para>
                /// </summary>
                [NameInMap("Category")]
                [Validation(Required=false)]
                public string Category { get; set; }

                /// <summary>
                /// <para>The number of times the rule is hit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("Count")]
                [Validation(Required=false)]
                public long? Count { get; set; }

                /// <summary>
                /// <para>The hit samples returned for the entry.</para>
                /// </summary>
                [NameInMap("Data")]
                [Validation(Required=false)]
                public List<string> Data { get; set; }

                /// <summary>
                /// <para>The description of the hit data category or rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Email address</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The ID of the identification rule associated with the hit entry.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2601</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The sensitivity level of the hit entry.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("SensitiveLevel")]
                [Validation(Required=false)]
                public long? SensitiveLevel { get; set; }

            }

            /// <summary>
            /// <para>The size of the object. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1048576</para>
            /// </summary>
            [NameInMap("Size")]
            [Validation(Required=false)]
            public long? Size { get; set; }

            /// <summary>
            /// <para>The ID of the identification template used for OSS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>99</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public long? TemplateId { get; set; }

        }

        /// <summary>
        /// <para>The result ID of the identification task. Pass this ID back as the ResultId request parameter when you query the results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6ba7b811-9dad-41d1-80b4-00c04fd430c8</para>
        /// </summary>
        [NameInMap("ResultId")]
        [Validation(Required=false)]
        public string ResultId { get; set; }

        /// <summary>
        /// <para>The asynchronous status of the single-file identification task. This status determines whether to continue querying the results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>PROCESSING</c>: The task is submitted or being processed. Retain the ResultId and continue to query the results by using the same region, bucket, and object name.</description></item>
        /// <item><description><c>SUCCESS</c>: The identification task is complete. Read Result to obtain the hit data and risk level.</description></item>
        /// <item><description><c>FAILED</c>: The identification task failed. Read ErrorMessage and check object access or file format, or resubmit the task based on the cause.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PROCESSING</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
