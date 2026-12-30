// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class UpdateKnowledgeFileTitleRequest : TeaModel {
        /// <summary>
        /// <para>The database cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp19aaaaaa****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The file ID. Specify either FileId or FileLocation. You cannot specify both or neither. When you perform operations based on file search results, pass the matched_file_id value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("FileId")]
        [Validation(Required=false)]
        public string FileId { get; set; }

        /// <summary>
        /// <para>The address of the knowledge base document. Specify either FileLocation or FileId. You cannot specify both or neither.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://bucket/doc.pdf</para>
        /// </summary>
        [NameInMap("FileLocation")]
        [Validation(Required=false)]
        public string FileLocation { get; set; }

        /// <summary>
        /// <para>The file title. This parameter is required. Pass a string to set a custom title. The case of the input is preserved when saved. Pass JSON null to clear the custom title and restore the URL-decoded file name of the record. The title must be 1 to 255 characters in length after leading and trailing spaces are removed. Control characters and line breaks are not allowed. The file name extension can be omitted. If provided, it must match the original file name extension, ignoring case. Version numbers such as V2.0 are not considered file name extensions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Legend game delivery details</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
