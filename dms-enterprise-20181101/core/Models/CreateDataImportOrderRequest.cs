// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class CreateDataImportOrderRequest : TeaModel {
        /// <summary>
        /// <para>The attachment key of the ticket, which is used to supplement the ticket information. You can call the <a href="https://help.aliyun.com/document_detail/206069.html">GetUserUploadFileJob</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order_attachment.txt</para>
        /// </summary>
        [NameInMap("AttachmentKey")]
        [Validation(Required=false)]
        public string AttachmentKey { get; set; }

        /// <summary>
        /// <para>The business background of the data import, which helps reduce communication costs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The ticket parameters.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Param")]
        [Validation(Required=false)]
        public CreateDataImportOrderRequestParam Param { get; set; }
        public class CreateDataImportOrderRequestParam : TeaModel {
            /// <summary>
            /// <para>The attachment key of the imported data. You can call the <a href="https://help.aliyun.com/document_detail/206069.html">GetUserUploadFileJob</a> operation to obtain the value of this parameter.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>upload_big_file_test_orders</para>
            /// </summary>
            [NameInMap("AttachmentName")]
            [Validation(Required=false)]
            public string AttachmentName { get; set; }

            /// <summary>
            /// <para>The reason for the data import.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Classify")]
            [Validation(Required=false)]
            public string Classify { get; set; }

            /// <summary>
            /// <para>Specifies whether the first row of the CSV file contains column names. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: The first row of the CSV file contains column names.</description></item>
            /// <item><description><b>false</b>: The first row of the CSV file contains data.</description></item>
            /// </list>
            /// <remarks>
            /// <para>If <b>FileType</b> is set to <b>CSV</b>, this parameter is required.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CsvFirstRowIsColumnDef")]
            [Validation(Required=false)]
            public bool? CsvFirstRowIsColumnDef { get; set; }

            /// <summary>
            /// <para>The list of databases to which data is to be imported. Currently, you can import data to only one database at a time.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("DbItemList")]
            [Validation(Required=false)]
            public List<CreateDataImportOrderRequestParamDbItemList> DbItemList { get; set; }
            public class CreateDataImportOrderRequestParamDbItemList : TeaModel {
                /// <summary>
                /// <para>The ID of the database. Databases are classified into physical databases and logical databases:</para>
                /// <list type="bullet">
                /// <item><description>Physical database ID: You can call the <a href="https://help.aliyun.com/document_detail/141873.html">ListDatabases</a> or <a href="https://help.aliyun.com/document_detail/141876.html">SearchDatabase</a> operation to obtain the value of this parameter.</description></item>
                /// <item><description>Logical database ID: You can call the <a href="https://help.aliyun.com/document_detail/141874.html">ListLogicDatabases</a> or <a href="https://help.aliyun.com/document_detail/141876.html">SearchDatabase</a> operation to obtain the value of this parameter.</description></item>
                /// </list>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1860****</para>
                /// </summary>
                [NameInMap("DbId")]
                [Validation(Required=false)]
                public long? DbId { get; set; }

                /// <summary>
                /// <para>Specifies whether the database is a logical database. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: The database is a logical database.</description></item>
                /// <item><description><b>false</b>: The database is a physical database.</description></item>
                /// </list>
                /// <remarks>
                /// <para>If you set this parameter to <b>true</b>, the destination database must be a logical database.</para>
                /// </remarks>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Logic")]
                [Validation(Required=false)]
                public bool? Logic { get; set; }

            }

            /// <summary>
            /// <para>The execution method of the ticket. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>COMMITOR</b>: The submitter executes the ticket after the ticket is approved.</description></item>
            /// <item><description><b>AUTO</b>: The ticket is automatically executed after it is approved.</description></item>
            /// <item><description><b>LAST_AUDITOR</b>: The last approver executes the ticket after the ticket is approved.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMMITOR</para>
            /// </summary>
            [NameInMap("ExecMode")]
            [Validation(Required=false)]
            public string ExecMode { get; set; }

            /// <summary>
            /// <para>The encoding format of the file. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>AUTO</b>: Automatic recognition.</description></item>
            /// <item><description><b>UTF-8</b>: UTF-8 encoding.</description></item>
            /// <item><description><b>GBK</b>: GBK encoding.</description></item>
            /// <item><description><b>ISO-8859-1</b>: ISO-8859-1 encoding.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AUTO</para>
            /// </summary>
            [NameInMap("FileEncoding")]
            [Validation(Required=false)]
            public string FileEncoding { get; set; }

            /// <summary>
            /// <para>The type of the file. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>SQL</b>: SQL file.</description></item>
            /// <item><description><b>CSV</b>: CSV file.</description></item>
            /// <item><description><b>EXCEL</b>: Excel file.</description></item>
            /// <item><description><b>JSON</b>: JSON file. Only specific databases, such as MongoDB, support JSON files.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CSV</para>
            /// </summary>
            [NameInMap("FileType")]
            [Validation(Required=false)]
            public string FileType { get; set; }

            /// <summary>
            /// <para>Specifies whether to ignore errors. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Ignores errors. If an error occurs, the failed SQL script is skipped and the execution continues.</description></item>
            /// <item><description><b>false</b>: Does not ignore errors. If an error occurs, the subsequent SQL scripts are interrupted and no longer executed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("IgnoreError")]
            [Validation(Required=false)]
            public bool? IgnoreError { get; set; }

            /// <summary>
            /// <para>The import mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>FAST_MODE</b>: Fast mode. The file is read during the execution phase, and the SQL statements are directly executed in the specified destination database. This mode has lower security than the safe mode but higher execution efficiency.</description></item>
            /// <item><description><b>SAFE_MODE</b>: Safe mode. The file is parsed during the precheck phase, and the SQL or CSV data is cached in the database. During the execution phase, the data is read from the cache and executed in the specified destination database. This mode has higher security but lower execution efficiency than the fast mode.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FAST_MODE</para>
            /// </summary>
            [NameInMap("ImportMode")]
            [Validation(Required=false)]
            public string ImportMode { get; set; }

            /// <summary>
            /// <para>The insert type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>INSERT</b>: The database checks the primary key when data is inserted. If a duplicate primary key exists, an error is reported.</description></item>
            /// <item><description><b>INSERT_IGNORE</b>: If an identical record already exists in the table, the new data is ignored.</description></item>
            /// <item><description><b>REPLACE_INTO</b>: If a row of data already exists in the table based on the primary key or unique index, the existing row is deleted before the new data is inserted.</description></item>
            /// </list>
            /// <remarks>
            /// <para>If <b>FileType</b> is set to <b>CSV</b>, this parameter is required.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>INSERT</para>
            /// </summary>
            [NameInMap("InsertType")]
            [Validation(Required=false)]
            public string InsertType { get; set; }

            /// <summary>
            /// <para>The attachment key of the rollback SQL statement. You can call the <a href="https://help.aliyun.com/document_detail/206069.html">GetUserUploadFileJob</a> operation to obtain the value of this parameter.</para>
            /// <remarks>
            /// <para>If <b>RollbackSqlType</b> is set to <b>ATTACHMENT</b>, this parameter is required.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>rollback.sql</para>
            /// </summary>
            [NameInMap("RollbackAttachmentName")]
            [Validation(Required=false)]
            public string RollbackAttachmentName { get; set; }

            /// <summary>
            /// <para>The rollback SQL statement.</para>
            /// <remarks>
            /// <para>If <b>RollbackSqlType</b> is set to <b>TEXT</b>, this parameter is required.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>empty</para>
            /// </summary>
            [NameInMap("RollbackSQL")]
            [Validation(Required=false)]
            public string RollbackSQL { get; set; }

            /// <summary>
            /// <para>The submission method of the rollback SQL statement. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>TEXT</b>: Text.</description></item>
            /// <item><description><b>ATTACHMENT</b>: Attachment.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>TEXT</para>
            /// </summary>
            [NameInMap("RollbackSqlType")]
            [Validation(Required=false)]
            public string RollbackSqlType { get; set; }

            /// <summary>
            /// <para>The name of the destination table to which data in the CSV file is imported.</para>
            /// <remarks>
            /// <para>If <b>FileType</b> is set to <b>CSV</b>, this parameter is required.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>Table_text</para>
            /// </summary>
            [NameInMap("TableName")]
            [Validation(Required=false)]
            public string TableName { get; set; }

        }

        /// <summary>
        /// <para>The UID of the Alibaba Cloud account that actually calls the API operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21400447956867****</para>
        /// </summary>
        [NameInMap("RealLoginUserUid")]
        [Validation(Required=false)]
        public string RealLoginUserUid { get; set; }

        /// <summary>
        /// <para>The list of relevant users.</para>
        /// </summary>
        [NameInMap("RelatedUserList")]
        [Validation(Required=false)]
        public List<long?> RelatedUserList { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> or <a href="https://help.aliyun.com/document_detail/198074.html">ListUserTenants</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
