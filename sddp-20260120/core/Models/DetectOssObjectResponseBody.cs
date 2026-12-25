// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sddp20260120.Models
{
    public class DetectOssObjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The reason for the detection failure. This parameter is returned when State is FAILED.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The file scan timed out. Please submit a new scan.</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The unique identifier of the API request, which is used to troubleshoot request issues. A new request ID is generated for each call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8D293EB5-36A9-4C53-A71F-CC78D749E3AD</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The detection result of a single OSS object. This parameter is returned only when State is SUCCESS.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public DetectOssObjectResponseBodyResult Result { get; set; }
        public class DetectOssObjectResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The name of the bucket where the detected object is located.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-bucket</para>
            /// </summary>
            [NameInMap("BucketName")]
            [Validation(Required=false)]
            public string BucketName { get; set; }

            /// <summary>
            /// <para>The ID of the file format determined by the detection engine.</para>
            /// 
            /// <b>Example:</b>
            /// <para>800021</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public long? Category { get; set; }

            /// <summary>
            /// <para>The code of the category to which the file belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("FileCategoryCode")]
            [Validation(Required=false)]
            public long? FileCategoryCode { get; set; }

            /// <summary>
            /// <para>The MD5 digest of the file content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>b8910f32add4d36365979687032deaf2</para>
            /// </summary>
            [NameInMap("FileMd5")]
            [Validation(Required=false)]
            public string FileMd5 { get; set; }

            /// <summary>
            /// <para>Indicates whether the object contains sensitive data. A value of true indicates that sensitive data is detected. A value of false indicates that no sensitive data is detected.</para>
            /// </summary>
            [NameInMap("IsSensitive")]
            [Validation(Required=false)]
            public bool? IsSensitive { get; set; }

            /// <summary>
            /// <para>The MIME type of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>text/csv</para>
            /// </summary>
            [NameInMap("MimeType")]
            [Validation(Required=false)]
            public string MimeType { get; set; }

            /// <summary>
            /// <para>The full name of the detected object, including the directory prefix.</para>
            /// 
            /// <b>Example:</b>
            /// <para>examples/devices.csv</para>
            /// </summary>
            [NameInMap("ObjectKey")]
            [Validation(Required=false)]
            public string ObjectKey { get; set; }

            /// <summary>
            /// <para>The ID of the object risk level evaluated by the detection template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("RiskLevelId")]
            [Validation(Required=false)]
            public long? RiskLevelId { get; set; }

            /// <summary>
            /// <para>The number of different detection rules matched by the object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RuleCount")]
            [Validation(Required=false)]
            public int? RuleCount { get; set; }

            /// <summary>
            /// <para>The total number of sensitive data samples returned by all rule hits. For the actual number of hits for each rule, see the corresponding Count.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("SensitiveCount")]
            [Validation(Required=false)]
            public int? SensitiveCount { get; set; }

            /// <summary>
            /// <para>The detection details of the rule hits, including the number of hits and samples.</para>
            /// </summary>
            [NameInMap("SensitiveData")]
            [Validation(Required=false)]
            public List<DetectOssObjectResponseBodyResultSensitiveData> SensitiveData { get; set; }
            public class DetectOssObjectResponseBodyResultSensitiveData : TeaModel {
                /// <summary>
                /// <para>The category of the data matched by the rule. If no category name is returned, this field is an empty string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Device identifier</para>
                /// </summary>
                [NameInMap("Category")]
                [Validation(Required=false)]
                public string Category { get; set; }

                /// <summary>
                /// <para>The number of times the rule is matched in the object, which may be greater than the number of samples in the Data array.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Count")]
                [Validation(Required=false)]
                public long? Count { get; set; }

                /// <summary>
                /// <para>The list of samples matched by the rule, which may contain the original sensitive text. Avoid recording samples directly in logs.</para>
                /// </summary>
                [NameInMap("Data")]
                [Validation(Required=false)]
                public List<string> Data { get; set; }

                /// <summary>
                /// <para>The name of the matched detection rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MAC address</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The ID of the matched detection rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2675</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The sensitivity level of the data matched by the rule. For the overall risk level of the object, see RiskLevelId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("SensitiveLevel")]
                [Validation(Required=false)]
                public long? SensitiveLevel { get; set; }

            }

            /// <summary>
            /// <para>The size of the object, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5321</para>
            /// </summary>
            [NameInMap("Size")]
            [Validation(Required=false)]
            public long? Size { get; set; }

            /// <summary>
            /// <para>The ID of the template actually used for this detection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public long? TemplateId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the detection result. Multiple queries for the same task share this ID. Pass it as ResultId in the next call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>832bce4f-2bb5-40cb-9777-b4502ac955af</para>
        /// </summary>
        [NameInMap("ResultId")]
        [Validation(Required=false)]
        public string ResultId { get; set; }

        /// <summary>
        /// <para>The status of the task. PROCESSING indicates that the task is being processed and you can continue to query. SUCCESS indicates that the detection is successful and you can read Result. FAILED indicates that the detection failed and you can view ErrorMessage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
