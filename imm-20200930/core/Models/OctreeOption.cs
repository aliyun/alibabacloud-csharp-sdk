// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class OctreeOption : TeaModel {
        /// <summary>
        /// <para>Specifies whether to downsample the point cloud file. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Downsamples the point cloud file. The coordinates of the center point of a voxel replace the coordinates of all points within the voxel, and the color is represented by the average color of all points within the voxel. In this case, PointResolution does not take effect.</description></item>
        /// <item><description>false: Performs detail encoding to encode the specific coordinates and colors within a voxel. This is implemented by calculating the offset of each point in the voxel from the lower-left corner of the voxel and using integer division by PointResolution to obtain integer coordinates. For colors, the color residual of each point relative to the average color within the voxel is encoded.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DoVoxelGridDownDownSampling")]
        [Validation(Required=false)]
        public bool? DoVoxelGridDownDownSampling { get; set; }

        /// <summary>
        /// <para>Currently, the octree only supports pcl. Default value: pcl.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pcl</para>
        /// </summary>
        [NameInMap("LibraryName")]
        [Validation(Required=false)]
        public string LibraryName { get; set; }

        /// <summary>
        /// <para>The minimum block size for octree partitioning, which is the edge length of a voxel. Default value: 0.01.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.01</para>
        /// </summary>
        [NameInMap("OctreeResolution")]
        [Validation(Required=false)]
        public double? OctreeResolution { get; set; }

        /// <summary>
        /// <para>The point cloud resolution. This variable determines the precision of point coordinates during encoding. Default value: 0.01.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.01</para>
        /// </summary>
        [NameInMap("PointResolution")]
        [Validation(Required=false)]
        public double? PointResolution { get; set; }

    }

}
