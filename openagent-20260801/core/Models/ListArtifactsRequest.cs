// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OpenAgent20260801.Models
{
    public class ListArtifactsRequest : TeaModel {
        /// <summary>
        /// <para>Filters artifact files by type. Separate multiple types with commas. Valid values: image, document, spreadsheet, ppt, html, code, and other. If you do not specify this parameter or leave it empty, files are not filtered by type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>document,spreadsheet</para>
        /// </summary>
        [NameInMap("fileTypes")]
        [Validation(Required=false)]
        public string FileTypes { get; set; }

        /// <summary>
        /// <para>Filters by a literal substring of the actual file name. Does not match the path or source name. Maximum length: 1024 characters. If you do not specify this parameter or pass an empty string, files are not filtered by file name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>report</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The maximum number of records to return per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Maximum length: 2048 characters. Do not specify this parameter for the first query. For subsequent queries, keep the filter conditions unchanged and pass the non-empty nextToken returned in the previous response as is.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ2IjoyLCJpZCI6MTIzNDV9</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
