// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OpenAgent20260801.Models
{
    public class ListJobScheduleArtifactsRequest : TeaModel {
        /// <summary>
        /// <para>Filters artifacts by file type. Separate multiple types with commas to form a union. Valid values: image (images), document (documents), spreadsheet (spreadsheets), ppt (presentations), html (web pages), code (code files), and other (others). If this parameter is not specified or is empty, no filtering by type is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>document,spreadsheet</para>
        /// </summary>
        [NameInMap("fileTypes")]
        [Validation(Required=false)]
        public string FileTypes { get; set; }

        /// <summary>
        /// <para>Filters artifacts by a literal substring of the actual file name. The path and source name are not matched. The maximum length is 1,024 characters. If this parameter is not specified or is an empty string, no filtering by file name is applied.</para>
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
        /// <para>The pagination cursor. The maximum length is 2,048 characters. Do not specify this parameter for the first query. For subsequent queries, keep the filter conditions unchanged and pass the non-empty nextToken returned in the previous response as is.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ2IjoyLCJpZCI6MTIzNDV9</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
