// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Bailian20231229.Models
{
    public class ListChunksRequest : TeaModel {
        /// <summary>
        /// <para>Fields is an array of field names used to filter non-private fields (prefixed with an underscore) in the Metadata field returned by this operation. By default, if Fields is empty, all non-private fields in the Metadata field are returned. If you want the returned Metadata field to contain only specific non-private fields, such as title, pass title here.</para>
        /// <para>Default value: empty.</para>
        /// </summary>
        [NameInMap("Fields")]
        [Validation(Required=false)]
        public List<string> Fields { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;</para>
        /// <para>The file ID, which is the FileId returned by the <b>AddFile</b> operation. You do not need to pass this field for data query or image Q&amp;A knowledge bases. You must pass this field for document search or audio/video search knowledge bases. You can also obtain the file ID by going to the <b>Files</b> tab on the <a href="https://bailian.console.aliyun.com/?tab=app#/data-center">Application Data</a> page and clicking the ID icon next to the file name. You can use the file ID to filter the returned chunks. Default value: empty.</para>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <para>The file ID, which is the FileId returned by the <b>AddFile</b> operation. You do not need to pass this field for data query or image Q&amp;A knowledge bases. You must pass this field for document search knowledge bases. You can also obtain the file ID by going to the <b>Files</b> tab on the <a href="https://modelstudio.console.alibabacloud.com/?tab=app#/data-center">Application Data</a> page and clicking the ID icon next to the file name. You can use the file ID to filter the returned chunks. Default value: empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>file_5f03dfea56da4050ab68d61871fc4cb3_xxxxxxxx</para>
        /// </summary>
        [NameInMap("FileId")]
        [Validation(Required=false)]
        public string FileId { get; set; }

        /// <summary>
        /// <para>This field is the file ID field in the legacy Alibaba Cloud Model Studio SDK. Its usage and default value are exactly the same as those of the FileId field. If you use the Alibaba Cloud Model Studio SDK of the following versions or later, we recommend that you use the FileId field to specify the file ID. If you use the Swift Alibaba Cloud Model Studio SDK, continue to use this field.</para>
        /// <list type="bullet">
        /// <item><description>Java (asynchronous): 1.0.18</description></item>
        /// <item><description>Java: 1.10.2</description></item>
        /// <item><description>TypeScript: 1.10.2</description></item>
        /// <item><description>Go: 1.10.2</description></item>
        /// <item><description>PHP: 1.10.2</description></item>
        /// <item><description>Python: 1.10.2</description></item>
        /// <item><description>C#: 1.10.2</description></item>
        /// <item><description>C++: 1.10.17</description></item>
        /// </list>
        /// <remarks>
        /// <para><b>How to check the Alibaba Cloud Model Studio SDK version</b>: Go to the &lt;props=&quot;china&quot;&gt;<a href="https://api.aliyun.com/api-tools/sdk/bailian?version=2023-12-29">Alibaba Cloud Model Studio SDK Center</a>&lt;props=&quot;intl&quot;&gt;<a href="https://api.alibabacloud.com/api-tools/sdk/bailian?version=2023-12-29">Alibaba Cloud Model Studio SDK Center</a>, click <b>Install</b> in the left-side navigation pane, select <b>2023-12-29</b> for the API version, select your programming language, and then click <b>Historical Versions</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>file_5f03dfea56da4050ab68d61871fc4cb3_xxxxxxxx</para>
        /// </summary>
        [NameInMap("Filed")]
        [Validation(Required=false)]
        public string Filed { get; set; }

        /// <summary>
        /// <para>The knowledge base ID, which is the Data.Id returned by the <b>CreateIndex</b> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>otoru9xxxx</para>
        /// </summary>
        [NameInMap("IndexId")]
        [Validation(Required=false)]
        public string IndexId { get; set; }

        /// <summary>
        /// <para>The page number to query. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNum")]
        [Validation(Required=false)]
        public int? PageNum { get; set; }

        /// <summary>
        /// <para>Specifies the number of text chunks to display per page in a paging query. Maximum value: 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

    }

}
