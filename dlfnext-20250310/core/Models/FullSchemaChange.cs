// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class FullSchemaChange : TeaModel {
        /// <summary>
        /// <para>The type of change.</para>
        /// 
        /// <b>Example:</b>
        /// <para>setOption</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The description. This parameter is required when action is UpdateComment or AddColumn.</para>
        /// 
        /// <b>Example:</b>
        /// <para>col_comment</para>
        /// </summary>
        [NameInMap("comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The data type of the field. This parameter is required when action is AddColumn.</para>
        /// </summary>
        [NameInMap("dataType")]
        [Validation(Required=false)]
        public FullDataType DataType { get; set; }

        /// <summary>
        /// <para>A list of table field names. This parameter is required when action is AddColumn, RenameColumn, DropColumn, UpdateColumnComment, UpdateColumnType, or UpdateColumnNullability.</para>
        /// </summary>
        [NameInMap("fieldNames")]
        [Validation(Required=false)]
        public List<string> FieldNames { get; set; }

        /// <summary>
        /// <para>Specifies whether the field can be null. This parameter is required when action is UpdateColumnType.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("keepNullability")]
        [Validation(Required=false)]
        public bool? KeepNullability { get; set; }

        /// <summary>
        /// <para>The key for the configuration. This parameter is required when action is SetOption or RemoveOption.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;true&quot;</para>
        /// </summary>
        [NameInMap("key")]
        [Validation(Required=false)]
        public string Key { get; set; }

        /// <summary>
        /// <para>The column to shift. This parameter is required when action is AddColumn or UpdateColumnPosition.</para>
        /// </summary>
        [NameInMap("move")]
        [Validation(Required=false)]
        public Move Move { get; set; }

        /// <summary>
        /// <para>The new description of the field. This parameter is required when action is UpdateColumnComment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>col_comment_test</para>
        /// </summary>
        [NameInMap("newComment")]
        [Validation(Required=false)]
        public string NewComment { get; set; }

        /// <summary>
        /// <para>The new data type of the field. This parameter is required when action is UpdateColumnType.</para>
        /// </summary>
        [NameInMap("newDataType")]
        [Validation(Required=false)]
        public FullDataType NewDataType { get; set; }

        /// <summary>
        /// <para>The new name of the field. This parameter is required when action is RenameColumn.</para>
        /// 
        /// <b>Example:</b>
        /// <para>new_col_test</para>
        /// </summary>
        [NameInMap("newName")]
        [Validation(Required=false)]
        public string NewName { get; set; }

        /// <summary>
        /// <para>Specifies whether the new field can be null. This parameter is required when action is UpdateColumnType.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("newNullability")]
        [Validation(Required=false)]
        public bool? NewNullability { get; set; }

        /// <summary>
        /// <para>The value of the configuration. This parameter is required when action is SetOption.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;manifest.delete-file-drop-stats&quot;</para>
        /// </summary>
        [NameInMap("value")]
        [Validation(Required=false)]
        public string Value { get; set; }

    }

}
