// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class CreateDocParserJobAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The name of the document to be parsed.</para>
        /// <remarks>
        /// <para>The name must include the file name extension. Only the .pdf extension is supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2.pdf</para>
        /// </summary>
        [NameInMap("FileName")]
        [Validation(Required=false)]
        public string FileName { get; set; }

        /// <summary>
        /// <para>The OSS URL of the document to be parsed.</para>
        /// <remarks>
        /// <para>This parameter is automatically populated when you use an SDK to call the operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://oss-cn-hangzhou.aliyuncs.com/storage/pdf/40184458-fbb0-44cf-a391-350628ceccdd17375122">https://oss-cn-hangzhou.aliyuncs.com/storage/pdf/40184458-fbb0-44cf-a391-350628ceccdd17375122</a>****</para>
        /// </summary>
        [NameInMap("FileUrl")]
        [Validation(Required=false)]
        public Stream FileUrlObject { get; set; }

        /// <summary>
        /// <para>The instance ID of DTS RagFlow.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dts-example-rag</para>
        /// </summary>
        [NameInMap("RagInstanceId")]
        [Validation(Required=false)]
        public string RagInstanceId { get; set; }

        /// <summary>
        /// <para>The ID of the region where the document parsing task resides. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzawhxxc****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The format of the output result after the parsing task is completed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zip</b>: ZIP archive.</description></item>
        /// <item><description><b>content</b>: Plain text.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zip</para>
        /// </summary>
        [NameInMap("ResultType")]
        [Validation(Required=false)]
        public string ResultType { get; set; }

    }

}
