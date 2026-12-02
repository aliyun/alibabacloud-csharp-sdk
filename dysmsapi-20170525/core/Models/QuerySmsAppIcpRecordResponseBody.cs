// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QuerySmsAppIcpRecordResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The request status code.</para>
        /// <list type="bullet">
        /// <item><description>A value of OK indicates that the request is successful.</description></item>
        /// <item><description>For other error codes, see <a href="https://help.aliyun.com/document_detail/101346.htm">Error codes</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of app ICP filing entity details.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<QuerySmsAppIcpRecordResponseBodyData> Data { get; set; }
        public class QuerySmsAppIcpRecordResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The approval date in the YYYY-MM-DD format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-01-01</para>
            /// </summary>
            [NameInMap("AppApprovalDate")]
            [Validation(Required=false)]
            public string AppApprovalDate { get; set; }

            /// <summary>
            /// <para>The ICP filing number or license number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("AppIcpLicenseNumber")]
            [Validation(Required=false)]
            public string AppIcpLicenseNumber { get; set; }

            /// <summary>
            /// <para>The app ICP filing material ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>51</para>
            /// </summary>
            [NameInMap("AppIcpRecordId")]
            [Validation(Required=false)]
            public long? AppIcpRecordId { get; set; }

            /// <summary>
            /// <para>The file key of the app ICP filing screenshot returned by OSS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000025<em><b><b>02/ac181696-</b></b>-49c6-90dc-50689267aa00_mhsjd8b8_17****</em>662348.jpeg</para>
            /// </summary>
            [NameInMap("AppIcpRecordPic")]
            [Validation(Required=false)]
            public string AppIcpRecordPic { get; set; }

            /// <summary>
            /// <para>The URL of the app ICP filing screenshot.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://alicom-fc-media.oss-cn-zhangjiakou.aliyuncs.com/100000****50802/afde****-496d-46e4-899d-b43758****8_mhk9oz0p_176224****542.png?Expires=1762****6&OSSAccessKeyId=bypFN****73PsLI&Signature=BygI9X****h7%2FXmFIo****FB2c%3D">https://alicom-fc-media.oss-cn-zhangjiakou.aliyuncs.com/100000****50802/afde****-496d-46e4-899d-b43758****8_mhk9oz0p_176224****542.png?Expires=1762****6&amp;OSSAccessKeyId=bypFN****73PsLI&amp;Signature=BygI9X****h7%2FXmFIo****FB2c%3D</a></para>
            /// </summary>
            [NameInMap("AppIcpRecordPicUrl")]
            [Validation(Required=false)]
            public string AppIcpRecordPicUrl { get; set; }

            /// <summary>
            /// <para>The name of the organizer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Alibaba Cloud</para>
            /// </summary>
            [NameInMap("AppPrincipalUnitName")]
            [Validation(Required=false)]
            public string AppPrincipalUnitName { get; set; }

            /// <summary>
            /// <para>The OSS key of the app runtime screenshot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample value</para>
            /// </summary>
            [NameInMap("AppRuntimePic")]
            [Validation(Required=false)]
            public string AppRuntimePic { get; set; }

            /// <summary>
            /// <para>The URL of the app runtime screenshot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample value</para>
            /// </summary>
            [NameInMap("AppRuntimePicUrl")]
            [Validation(Required=false)]
            public string AppRuntimePicUrl { get; set; }

            /// <summary>
            /// <para>The app service name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test</para>
            /// </summary>
            [NameInMap("AppServiceName")]
            [Validation(Required=false)]
            public string AppServiceName { get; set; }

            /// <summary>
            /// <para>The OSS key of the app store download screenshot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample value</para>
            /// </summary>
            [NameInMap("AppStoreDownloadPic")]
            [Validation(Required=false)]
            public string AppStoreDownloadPic { get; set; }

            /// <summary>
            /// <para>The URL of the app store download screenshot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample value</para>
            /// </summary>
            [NameInMap("AppStoreDownloadPicUrl")]
            [Validation(Required=false)]
            public string AppStoreDownloadPicUrl { get; set; }

            /// <summary>
            /// <para>The link to the app in the app store.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://apps.apple.com/cn/app/%E9%98%BF%E9%87%8C%E4%BA%91/id981011420">https://apps.apple.com/cn/app/%E9%98%BF%E9%87%8C%E4%BA%91/id981011420</a></para>
            /// </summary>
            [NameInMap("Domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

        }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C9955E63-8BFF-101D-80A1-E6998DFEFF1A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Specifies whether the operation is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: The operation is successful.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The operation fails.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
