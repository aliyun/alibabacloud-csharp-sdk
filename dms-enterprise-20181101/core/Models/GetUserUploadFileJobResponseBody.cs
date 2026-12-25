// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetUserUploadFileJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BDEFE9F2-B3B4-42D0-83AE-ECF9FC067DCD</para>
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

        /// <summary>
        /// <para>The details of the attachment upload task.</para>
        /// </summary>
        [NameInMap("UploadFileJobDetail")]
        [Validation(Required=false)]
        public GetUserUploadFileJobResponseBodyUploadFileJobDetail UploadFileJobDetail { get; set; }
        public class GetUserUploadFileJobResponseBodyUploadFileJobDetail : TeaModel {
            /// <summary>
            /// <para>The attachment key returned after the attachment is successfully uploaded. You can use this key when creating a ticket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>upload_3c7edea3-e4c3-4403-857d-737043036f69_test.sql</para>
            /// </summary>
            [NameInMap("AttachmentKey")]
            [Validation(Required=false)]
            public string AttachmentKey { get; set; }

            /// <summary>
            /// <para>The file name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test.sql</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The file size. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2968269</para>
            /// </summary>
            [NameInMap("FileSize")]
            [Validation(Required=false)]
            public long? FileSize { get; set; }

            /// <summary>
            /// <para>The purpose of the file upload. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>datacorrect</b>: Data change ticket.</description></item>
            /// <item><description><b>order_info_attachment</b>: Ticket attachment.</description></item>
            /// <item><description><b>big-file</b>: Batch data import.</description></item>
            /// <item><description><b>sqlreview</b>: SQL review.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>datacorrect</para>
            /// </summary>
            [NameInMap("FileSource")]
            [Validation(Required=false)]
            public string FileSource { get; set; }

            /// <summary>
            /// <para>The JobKey of the attachment upload task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>65254a4c1614235217749100e</para>
            /// </summary>
            [NameInMap("JobKey")]
            [Validation(Required=false)]
            public string JobKey { get; set; }

            /// <summary>
            /// <para>The status of the attachment upload task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>INIT</b>: Initialized.</description></item>
            /// <item><description><b>PENDING</b>: Waiting for task fetching.</description></item>
            /// <item><description><b>BE_SCHEDULED</b>: Waiting to be scheduled.</description></item>
            /// <item><description><b>FAIL</b>: Execution failed.</description></item>
            /// <item><description><b>SUCCESS</b>: Execution succeeded.</description></item>
            /// <item><description><b>RUNNING</b>: Running.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("JobStatus")]
            [Validation(Required=false)]
            public string JobStatus { get; set; }

            /// <summary>
            /// <para>The description of the task status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>success</para>
            /// </summary>
            [NameInMap("JobStatusDesc")]
            [Validation(Required=false)]
            public string JobStatusDesc { get; set; }

            /// <summary>
            /// <para>The OSS information of the uploaded attachment.</para>
            /// <remarks>
            /// <para>This parameter is displayed when the <b>UploadType</b> parameter is set to <b>OSS</b>.</para>
            /// </remarks>
            /// </summary>
            [NameInMap("UploadOSSParam")]
            [Validation(Required=false)]
            public GetUserUploadFileJobResponseBodyUploadFileJobDetailUploadOSSParam UploadOSSParam { get; set; }
            public class GetUserUploadFileJobResponseBodyUploadFileJobDetailUploadOSSParam : TeaModel {
                /// <summary>
                /// <para>The unique identifier of the OSS bucket.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test_bucket</para>
                /// </summary>
                [NameInMap("BucketName")]
                [Validation(Required=false)]
                public string BucketName { get; set; }

                /// <summary>
                /// <para>The endpoint of OSS.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://oss-cn-hangzhou.aliyuncs.com">http://oss-cn-hangzhou.aliyuncs.com</a></para>
                /// </summary>
                [NameInMap("Endpoint")]
                [Validation(Required=false)]
                public string Endpoint { get; set; }

                /// <summary>
                /// <para>The name of the OSS object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test.sql</para>
                /// </summary>
                [NameInMap("ObjectName")]
                [Validation(Required=false)]
                public string ObjectName { get; set; }

            }

            /// <summary>
            /// <para>The type of the attachment upload task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>URL</b></description></item>
            /// <item><description><b>OSS</b></description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>URL</para>
            /// </summary>
            [NameInMap("UploadType")]
            [Validation(Required=false)]
            public string UploadType { get; set; }

            /// <summary>
            /// <para>The URL of the uploaded attachment.</para>
            /// <remarks>
            /// <para>This parameter is displayed when the <b>UploadType</b> parameter is set to <b>URL</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://xxxx/test.sql">http://xxxx/test.sql</a></para>
            /// </summary>
            [NameInMap("UploadURL")]
            [Validation(Required=false)]
            public string UploadURL { get; set; }

            /// <summary>
            /// <para>The uploaded size. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2968269</para>
            /// </summary>
            [NameInMap("UploadedSize")]
            [Validation(Required=false)]
            public long? UploadedSize { get; set; }

        }

    }

}
