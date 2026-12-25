// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class CreateUploadOSSFileJobRequest : TeaModel {
        /// <summary>
        /// <para>The file name.</para>
        /// <remarks>
        /// <para>The file name must end with .txt or .sql, such as test.txt.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test.sql</para>
        /// </summary>
        [NameInMap("FileName")]
        [Validation(Required=false)]
        public string FileName { get; set; }

        /// <summary>
        /// <para>The purpose of uploading the attachment. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>datacorrect</b>: data change ticket</description></item>
        /// <item><description><b>order_info_attachment</b>: ticket attachment</description></item>
        /// <item><description><b>big-file</b>: batch data import</description></item>
        /// <item><description><b>sqlreview</b>: SQL review</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>datacorrect</para>
        /// </summary>
        [NameInMap("FileSource")]
        [Validation(Required=false)]
        public string FileSource { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can obtain the tenant ID by moving the pointer over the profile picture in the upper-right corner of the console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>-1</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

        /// <summary>
        /// <para>The OSS information.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("UploadTarget")]
        [Validation(Required=false)]
        public CreateUploadOSSFileJobRequestUploadTarget UploadTarget { get; set; }
        public class CreateUploadOSSFileJobRequestUploadTarget : TeaModel {
            /// <summary>
            /// <para>The unique identifier of the OSS bucket.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_bucket</para>
            /// </summary>
            [NameInMap("BucketName")]
            [Validation(Required=false)]
            public string BucketName { get; set; }

            /// <summary>
            /// <para>The OSS endpoint.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://oss-cn-hangzhou.aliyuncs.com">http://oss-cn-hangzhou.aliyuncs.com</a></para>
            /// </summary>
            [NameInMap("Endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The name of the OSS object.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test.sql</para>
            /// </summary>
            [NameInMap("ObjectName")]
            [Validation(Required=false)]
            public string ObjectName { get; set; }

        }

    }

}
