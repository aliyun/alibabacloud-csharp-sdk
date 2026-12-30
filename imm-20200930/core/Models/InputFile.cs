// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class InputFile : TeaModel {
        /// <summary>
        /// <para>The list of address information.</para>
        /// <remarks>
        /// <para>Notice: This field takes effect only for the UpdateFileMeta and BatchUpdateFileMeta operations.</notice></para>
        /// </remarks>
        /// </summary>
        [NameInMap("Addresses")]
        [Validation(Required=false)]
        public List<Address> Addresses { get; set; }

        /// <summary>
        /// <para>The album.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FirstAlbum</para>
        /// </summary>
        [NameInMap("Album")]
        [Validation(Required=false)]
        public string Album { get; set; }

        /// <summary>
        /// <para>The album artist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Jane</para>
        /// </summary>
        [NameInMap("AlbumArtist")]
        [Validation(Required=false)]
        public string AlbumArtist { get; set; }

        /// <summary>
        /// <para>The artist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Jane</para>
        /// </summary>
        [NameInMap("Artist")]
        [Validation(Required=false)]
        public string Artist { get; set; }

        /// <summary>
        /// <para>The composer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Jane</para>
        /// </summary>
        [NameInMap("Composer")]
        [Validation(Required=false)]
        public string Composer { get; set; }

        /// <summary>
        /// <para>Optional. Leave this field empty in most cases. The content type (MIME type) of the file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>image/jpeg</para>
        /// </summary>
        [NameInMap("ContentType")]
        [Validation(Required=false)]
        public string ContentType { get; set; }

        /// <summary>
        /// <para>Optional. The custom ID of the file. After the file is indexed into the dataset, this ID is stored as an attribute of the row metadata to associate and map the file with your business system. You can specify this value based on your business requirements, such as associating a URI with an ID in your system. Specify a globally unique value.</para>
        /// <para>During queries, this field supports prefix queries and sorting. For more information, see <a href="https://help.aliyun.com/document_detail/2743991.html">Supported fields and operators</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>member-image-id-0001</para>
        /// </summary>
        [NameInMap("CustomId")]
        [Validation(Required=false)]
        public string CustomId { get; set; }

        /// <summary>
        /// <para>Optional. The list of custom labels for the file. This field stores custom key names and key-value pairs for your business. You can use these labels as filters during queries. For more information, see <a href="https://help.aliyun.com/document_detail/2743991.html">Supported fields and operators</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;MemberName&quot;: &quot;Tim&quot;,
        ///       &quot;Enabled&quot;: &quot;True&quot;,
        ///       &quot;ItemCount&quot;: &quot;10&quot;
        /// }</para>
        /// </summary>
        [NameInMap("CustomLabels")]
        [Validation(Required=false)]
        public Dictionary<string, object> CustomLabels { get; set; }

        /// <summary>
        /// <para>Optional. The list of figures to be updated. This field is used to remove a figure from a figure group or modify a figure group. For more information, see <a href="https://help.aliyun.com/document_detail/477175.html">Face clustering</a>.</para>
        /// <remarks>
        /// <para>Notice: This field takes effect only for the UpdateFileMeta and BatchUpdateFileMeta operations.</notice></para>
        /// </remarks>
        /// </summary>
        [NameInMap("Figures")]
        [Validation(Required=false)]
        public List<InputFileFigures> Figures { get; set; }
        public class InputFileFigures : TeaModel {
            /// <summary>
            /// <para>The ID of the figure cluster. This includes the following reserved special cluster ID names:</para>
            /// <list type="bullet">
            /// <item><description><para>figure-cluster-id-independent: The face does not have a suitable group at the moment. When new images are added to the dataset and face clustering is performed, this face may be assigned to a group.</para>
            /// </description></item>
            /// <item><description><para>figure-cluster-id-unavailable: The face has not been clustered yet. That is, face clustering has not been performed after new images are added to the dataset.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Cluster-dbe72fec-b84c-4ab6-885b-3678e64****</para>
            /// </summary>
            [NameInMap("FigureClusterId")]
            [Validation(Required=false)]
            public string FigureClusterId { get; set; }

            /// <summary>
            /// <para>The ID of the figure object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2cb3c51e-b406-4b0c-af1b-897d88e1****</para>
            /// </summary>
            [NameInMap("FigureId")]
            [Validation(Required=false)]
            public string FigureId { get; set; }

            /// <summary>
            /// <para>The figure type. Set this field to the fixed value <c>face</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>face</para>
            /// </summary>
            [NameInMap("FigureType")]
            [Validation(Required=false)]
            public string FigureType { get; set; }

        }

        /// <summary>
        /// <para>Optional. Leave this field empty in most cases. The hash value of the file. This field is required only when the URI is a PDS URI.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1d9c280a7c4f67f7ef873e28449dbe17</para>
        /// </summary>
        [NameInMap("FileHash")]
        [Validation(Required=false)]
        public string FileHash { get; set; }

        /// <summary>
        /// <para>The list of intelligent labels.</para>
        /// <remarks>
        /// <para>Notice: This field takes effect only for the UpdateFileMeta and BatchUpdateFileMeta operations.</notice></para>
        /// </remarks>
        /// </summary>
        [NameInMap("Labels")]
        [Validation(Required=false)]
        public List<Label> Labels { get; set; }

        /// <summary>
        /// <para>The GPS latitude and longitude information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30.134390,120.074997</para>
        /// </summary>
        [NameInMap("LatLong")]
        [Validation(Required=false)]
        public string LatLong { get; set; }

        /// <summary>
        /// <para>Optional. Leave this field empty in most cases. The media type of the file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>image</para>
        /// </summary>
        [NameInMap("MediaType")]
        [Validation(Required=false)]
        public string MediaType { get; set; }

        /// <summary>
        /// <para>Optional. Leave this field empty in most cases. The path of the OSS file. This field is optional only when the URI is a PDS URI.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://test-bucket/test-object.jpg</para>
        /// </summary>
        [NameInMap("OSSURI")]
        [Validation(Required=false)]
        public string OSSURI { get; set; }

        /// <summary>
        /// <para>The performer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Jane</para>
        /// </summary>
        [NameInMap("Performer")]
        [Validation(Required=false)]
        public string Performer { get; set; }

        /// <summary>
        /// <para>The time when the photo was taken.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-06-29T14:50:13.011643661+08:00</para>
        /// </summary>
        [NameInMap("ProduceTime")]
        [Validation(Required=false)]
        public string ProduceTime { get; set; }

        /// <summary>
        /// <para>The title of the file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>Required. The URI of the file object to be indexed or whose metadata is to be updated in the current request. OSS and PDS URIs are supported.</para>
        /// <para>The format of an OSS URI is <c>oss://${Bucket}/${Object}</c>, where <c>${Bucket}</c> is the name of the OSS bucket that resides in the same region as the current project, and <c>${Object}</c> is the full path of the file including the file name extension.</para>
        /// <para>The format of a PDS URI is <c>pds://domains/${domain}/drives/${drive}/files/${file}/revisions/${revision}</c>.</para>
        /// <remarks>
        /// <para>Notice: URIs that start with <c>HTTP</c> are not supported.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>oss://test-bucket/test-object</para>
        /// </summary>
        [NameInMap("URI")]
        [Validation(Required=false)]
        public string URI { get; set; }

    }

}
