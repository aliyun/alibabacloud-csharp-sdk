// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class UploadFileAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The site ID. You can obtain the site ID by calling the <a href="https://help.aliyun.com/document_detail/2850189.html">ListSites</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789****</para>
        /// </summary>
        [NameInMap("SiteId")]
        [Validation(Required=false)]
        public long? SiteId { get; set; }

        /// <summary>
        /// <para>The type of the refresh or prefetch task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>file</b>: file refresh. This is the default value.</description></item>
        /// <item><description><b>preload</b>: file prefetch.</description></item>
        /// <item><description><b>directory</b>: directory refresh.</description></item>
        /// <item><description><b>ignoreParams</b>: parameter-ignored refresh.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>file</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The name of the upload task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>purge_task_2024_11_11</para>
        /// </summary>
        [NameInMap("UploadTaskName")]
        [Validation(Required=false)]
        public string UploadTaskName { get; set; }

        /// <summary>
        /// <para>The URL of the file stored in OSS for refresh or prefetch. The Url parameter accepts URLs in the following formats:</para>
        /// <list type="bullet">
        /// <item><description><para>Transit URL (recommended): automatically generated through the file transfer feature in the ESA console or SDK.</para>
        /// </description></item>
        /// <item><description><para>OSS pre-signed HTTPS URL: generated after you upload the file to an authorized OSS bucket. The isFileTransferUrl field indicates whether the transit URL mode is used.</para>
        /// </description></item>
        /// <item><description><para>Any publicly accessible HTTP(S) URL: in non-SDK scenarios, you can upload the file to any publicly accessible HTTP service and enter the URL. The URL is not limited to an OSS address.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://XXXXXX.oss-cn-hangzhou.aliyuncs.com/%7Bprefix%7D_%7Baccount_uid%7D_%7Bhash%7D">https://XXXXXX.oss-cn-hangzhou.aliyuncs.com/{prefix}_{account_uid}_{hash}</a></para>
        /// </summary>
        [NameInMap("Url")]
        [Validation(Required=false)]
        public Stream UrlObject { get; set; }

    }

}
