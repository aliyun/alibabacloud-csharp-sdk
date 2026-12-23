// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class AddStoryFilesRequest : TeaModel {
        /// <summary>
        /// <para>The dataset name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-dataset</para>
        /// </summary>
        [NameInMap("DatasetName")]
        [Validation(Required=false)]
        public string DatasetName { get; set; }

        /// <summary>
        /// <para>The list of files to add.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Files")]
        [Validation(Required=false)]
        public List<AddStoryFilesRequestFiles> Files { get; set; }
        public class AddStoryFilesRequestFiles : TeaModel {
            /// <summary>
            /// <para>The storage location of the file.</para>
            /// <para>The OSS address format is oss://${Bucket}/${Object}, where <c>${Bucket}</c> is the name of the OSS bucket that resides in the same area as the current project, and <c>${Object}</c> is the full path of the file including the file name extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/test-object</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

        }

        /// <summary>
        /// <para>The story ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testid</para>
        /// </summary>
        [NameInMap("ObjectId")]
        [Validation(Required=false)]
        public string ObjectId { get; set; }

        /// <summary>
        /// <para>The project name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-project</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

    }

}
