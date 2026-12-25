// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class CreateUploadFileJobRequest : TeaModel {
        /// <summary>
        /// <para>The file name.</para>
        /// <remarks>
        /// <para>The file name must end with .txt or .sql, such as test.txt or test.sql.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test.txt</para>
        /// </summary>
        [NameInMap("FileName")]
        [Validation(Required=false)]
        public string FileName { get; set; }

        /// <summary>
        /// <para>The purpose of the uploaded attachment. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>datacorrect</b>: Data change ticket.</description></item>
        /// <item><description><b>order_info_attachment</b>: Ticket attachment.</description></item>
        /// <item><description><b>big-file</b>: Batch data import.</description></item>
        /// <item><description><b>sqlreview</b>: SQL review.</description></item>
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
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

        /// <summary>
        /// <para>The URL of the uploaded attachment. Only HTTP and HTTPS URLs are supported.</para>
        /// <remarks>
        /// <para>You can upload an object to a bucket and obtain the shared URL of the object. For more information, see <a href="https://help.aliyun.com/document_detail/195674.html">Share objects</a>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://XXX.oss-cn-hangzhou.aliyuncs.com/test.txt">https://XXX.oss-cn-hangzhou.aliyuncs.com/test.txt</a></para>
        /// </summary>
        [NameInMap("UploadURL")]
        [Validation(Required=false)]
        public string UploadURL { get; set; }

    }

}
