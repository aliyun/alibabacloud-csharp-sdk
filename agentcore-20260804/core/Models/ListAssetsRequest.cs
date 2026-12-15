// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListAssetsRequest : TeaModel {
        /// <summary>
        /// <para>Filters assets by the original file name prefix. The maximum length is 255 characters. If you omit this parameter or leave it empty, no filtering is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>guide</para>
        /// </summary>
        [NameInMap("fileNamePrefix")]
        [Validation(Required=false)]
        public string FileNamePrefix { get; set; }

        /// <summary>
        /// <para>The maximum number of assets to return per page. The maximum value is 100. If you omit this parameter or set it to 0, the default value 20 is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The opaque nextToken returned in the previous response. It is a composite cursor based on the upload time and asset ID, and is bound to the resource scope and filter conditions. Do not pass this parameter for the first request. If you change the resource or filter conditions, start from the first page. Do not parse or modify the token. If you use a legacy or cross-scope token, an InvalidParameter error is returned. In this case, clear the token and query again. Overwriting an upload changes its sorting position, and pagination does not guarantee a cross-page snapshot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-next-token</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Filters assets by their current processing status. If you omit this parameter, no filtering is applied. Deleted assets are not included in the list. If you set the status to DELETED, an empty list is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>COMPLETED</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
