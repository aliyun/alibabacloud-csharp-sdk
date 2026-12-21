// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetCspmAiReportExportInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The signed OSS download URL of the report PDF file. This is the value saved in the export record and points to the cspm-ai-report/{aliUid}/{reportId}.pdf object. This parameter is available when ExportStatus is set to SUCCESS. If the export fails, an empty string is returned. This operation does not regenerate the URL. If the URL expires, you must call ExportCspmAiReport again.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/cspm-ai-report/1234567890/e25d171bf21a487b819a96d607641e36.pdf?Expires=1779182000&OSSAccessKeyId=****&Signature=">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/cspm-ai-report/1234567890/e25d171bf21a487b819a96d607641e36.pdf?Expires=1779182000&amp;OSSAccessKeyId=****&amp;Signature=</a>****</para>
        /// </summary>
        [NameInMap("DownloadUrl")]
        [Validation(Required=false)]
        public string DownloadUrl { get; set; }

        /// <summary>
        /// <para>A reserved field. The server does not return this field in the current version. The value is always empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-05-19</para>
        /// </summary>
        [NameInMap("ExportDate")]
        [Validation(Required=false)]
        public string ExportDate { get; set; }

        /// <summary>
        /// <para>The ID of the export task. The value is a 32-character hexadecimal string and echoes the ExportId in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a3f5c9d2e7b1486092d4f6a8c0e2b4d6</para>
        /// </summary>
        [NameInMap("ExportId")]
        [Validation(Required=false)]
        public string ExportId { get; set; }

        /// <summary>
        /// <para>The export status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PENDING</b>: Pending. This is a reserved value and is not returned in the current version.</description></item>
        /// <item><description><b>PROCESSING</b>: Processing. This is a reserved value and is not returned in the current version.</description></item>
        /// <item><description><b>SUCCESS</b>: The export succeeded and the report is available for download.</description></item>
        /// <item><description><b>FAILED</b>: The export failed.
        /// The current export process is synchronous. Only SUCCESS or FAILED is returned.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("ExportStatus")]
        [Validation(Required=false)]
        public string ExportStatus { get; set; }

        /// <summary>
        /// <para>The name of the exported file. This is a reserved field. The server does not return this field in the current version. The value is always empty. The actual name of the OSS object is {reportId}.pdf, which is not returned in this field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e25d171bf21a487b819a96d607641e36.pdf</para>
        /// </summary>
        [NameInMap("FileName")]
        [Validation(Required=false)]
        public string FileName { get; set; }

        /// <summary>
        /// <para>The prompt message. This is a reserved field. The server does not return this field in the current version. The value is always empty. If a call fails, the error message is located in the top-level Message parameter of the response, not in this field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-message</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the associated report. The value is a 32-character hexadecimal string and is the same as the ReportId parameter returned by the SubmitCspmAiReport operation or included in the ListCspmAiReportHistory response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e25d171bf21a487b819a96d607641e36</para>
        /// </summary>
        [NameInMap("ReportId")]
        [Validation(Required=false)]
        public string ReportId { get; set; }

        /// <summary>
        /// <para><b>The request ID.</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>CB03A801-7A37-5686-8DC2-0B2A5E8B0011</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The expiration time of the download URL. The value is a UNIX timestamp in milliseconds. This corresponds to the url_expire_time field in the export record, which is calculated by adding the validity period in seconds multiplied by 1,000 to the time when the signature is generated. For example, the validity period can be configured as 3,600 seconds. If the URL expires, you must call ExportCspmAiReport again to refresh the download URL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1779182000000</para>
        /// </summary>
        [NameInMap("UrlExpiredTime")]
        [Validation(Required=false)]
        public long? UrlExpiredTime { get; set; }

    }

}
